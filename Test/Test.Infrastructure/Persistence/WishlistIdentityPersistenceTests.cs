using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Shared.ValueObject;
using Shop.Infrastructure.Persistent.Ef;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class WishlistIdentityPersistenceTests
    {
        [Fact]
        public void Model_uses_long_identity_and_creation_timestamp()
        {
            //Arrange
            using var context = CreateContext("KetabKhone_Test_" + Guid.NewGuid().ToString("N"));
            var type = context.Model.GetEntityTypes().Single(x => x.ClrType == typeof(WishlistItem));

            //Acct
            var id = type.FindProperty(nameof(WishlistItem.Id));
            var createdAt = type.FindProperty(nameof(WishlistItem.CreatedAt));

            //Assert
            Assert.NotNull(id);
            Assert.Equal(typeof(long), id.ClrType);
            Assert.Equal(Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.OnAdd, id.ValueGenerated);
            Assert.NotNull(createdAt);
            Assert.False(createdAt.IsShadowProperty());
            Assert.False(context.Database.HasPendingModelChanges());
        }

        [SqlServerFact]
        public async Task Generated_ids_round_trip_delete_correct_child_and_protect_populated_downgrade()
        {
            //Arrange
            var database = "KetabKhone_Test_" + Guid.NewGuid().ToString("N");
            await using var context = CreateContext(database);
            try
            {
                await context.Database.MigrateAsync();
                var (user, book, edition) = await Seed(context);
                var wishlist = new Wishlist(user.Id);
                var first = wishlist.Add(book.Id, null, null, null);
                var second = wishlist.Add(book.Id, edition.Id, 100m, null);
                var createdAt = first.CreatedAt;
                context.Add(wishlist);

                //Acct
                await context.SaveChangesAsync();

                //Assert
                Assert.True(first.Id > 0);
                Assert.True(second.Id > 0);
                Assert.NotEqual(first.Id, second.Id);
                Assert.Equal(wishlist.Id, first.WishlistId);
                var firstId = first.Id;
                var secondId = second.Id;
                context.ChangeTracker.Clear();

                //Acct
                var loaded = await context.Wishlists.AsTracking().SingleAsync(x => x.Id == wishlist.Id);
                Assert.Equal(createdAt, loaded.Items.Single(x => x.Id == firstId).CreatedAt);
                loaded.Remove(firstId);
                await context.SaveChangesAsync();
                context.ChangeTracker.Clear();

                //Assert
                var remaining = Assert.Single((await context.Wishlists.SingleAsync(x => x.Id == wishlist.Id)).Items);
                Assert.Equal(secondId, remaining.Id);
                Assert.NotEqual(default, remaining.CreatedAt);
                Assert.NotEqual(default, createdAt);

                //Acct
                var error = await Assert.ThrowsAsync<SqlException>(() => context.GetService<IMigrator>()
                    .MigrateAsync("20261017105104_IntroduceAuthorAggregate"));

                //Assert
                Assert.Equal(51006, error.Number);
                Assert.Single((await context.Wishlists.SingleAsync(x => x.Id == wishlist.Id)).Items);
            }
            finally { await DeleteTestDatabase(context, database); }
        }

        [SqlServerFact]
        public async Task Upgrade_rejects_legacy_rows_without_losing_their_guid_identity()
        {
            //Arrange
            var database = "KetabKhone_Test_" + Guid.NewGuid().ToString("N");
            await using var context = CreateContext(database);
            try
            {
                await context.Database.MigrateAsync();
                var (user, book, _) = await Seed(context);
                var wishlist = new Wishlist(user.Id);
                context.Add(wishlist);
                await context.SaveChangesAsync();
                var migrator = context.GetService<IMigrator>();
                await migrator.MigrateAsync("20261017105104_IntroduceAuthorAggregate");
                var legacyId = Guid.NewGuid();
                await context.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO [user].[WishlistItems] ([Id],[WishlistId],[BookId]) VALUES ({legacyId},{wishlist.Id},{book.Id})");

                //Acct
                var error = await Assert.ThrowsAsync<SqlException>(() => migrator.MigrateAsync());

                //Assert
                Assert.Equal(51005, error.Number);
                var savedId = await context.Database.SqlQuery<Guid>($"SELECT [Id] AS [Value] FROM [user].[WishlistItems]").SingleAsync();
                Assert.Equal(legacyId, savedId);
                Assert.Equal(3, (await context.Database.GetAppliedMigrationsAsync()).Count());
            }
            finally { await DeleteTestDatabase(context, database); }
        }

        private static ShopContext CreateContext(string database) => new(new DbContextOptionsBuilder<ShopContext>()
            .UseSqlServer($"Server=(localdb)\\MSSQLLocalDB;Database={database};Integrated Security=true;TrustServerCertificate=true;Pooling=false").Options);

        private static async Task DeleteTestDatabase(ShopContext context, string database)
        {
            if (!database.StartsWith("KetabKhone_Test_", StringComparison.Ordinal) ||
                !Guid.TryParseExact(database["KetabKhone_Test_".Length..], "N", out _))
                throw new InvalidOperationException("Refusing to delete a non-test database.");
            await context.Database.EnsureDeletedAsync();
        }

        private static async Task<(User User, Book Book, BookEdition Edition)> Seed(ShopContext context)
        {
            var services = new DomainServices();
            var seo = new SeoData("Title", "Description", "Keywords", true, "/test", "{}");
            var user = User.Register("identity@example.com", "test-hash", services);
            var root = new Category("Root", new Slug("root"), seo, services);
            context.AddRange(user, root);
            await context.SaveChangesAsync();
            root.AddChild("Child", new Slug("child"), seo with { }, services);
            await context.SaveChangesAsync();
            var child = root.Children.Single();
            child.AddChild("Leaf", new Slug("leaf"), seo with { }, services);
            await context.SaveChangesAsync();
            var book = new Book(services, "Book", "cover.jpg", "Description", root.Id, child.Id,
                child.Children.Single().Id, new Slug("book"), seo with { });
            context.Add(book);
            await context.SaveChangesAsync();
            var edition = new BookEdition(book.Id, null, "Publisher", null, "fa", 1403, 1, 100, BookFormat.Paperback);
            context.Add(edition);
            await context.SaveChangesAsync();
            return (user, book, edition);
        }

        private sealed class DomainServices : IUserDomainService, ICategoryDomainService, IBookDomainService
        {
            public bool IsEmailExist(string email) => false;
            public bool IsPhoneNumberExist(string phoneNumber) => false;
            public bool SlugIsExist(Slug slug) => false;
            public bool CategoryHierarchyIsValid(long root, long child, long leaf) => true;
        }
    }
}

using Shop.Domain.Shared;
using Common.Domain;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Shared.ValueObject;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.Ef;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class MappingAndMigrationTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public MappingAndMigrationTests(SqlTestDatabase database) => _database = database;

        [SqlServerFact]
        public async Task Owned_collections_support_removal_replacement_and_cascade_without_deleting_independent_roots()
        {
            await using var session = await _database.OpenSession();
            await FinancialGraph.Create(session, _database);
            var books = session.Get<IBookRepository>();
            var book = await books.GetTracking(_database.BookId);
            Assert.NotNull(book);
            book.RemoveImage(Assert.Single(book.Images).Id);
            book.SetSpecification(new() { new BookSpecification("Binding", "Hardcover") });
            var users = session.Get<IUserRepository>();
            var user = await users.GetTracking(_database.UserId);
            Assert.NotNull(user);
            user.RemoveAddress(Assert.Single(user.Addresses).Id);
            user.SetRole(new());
            var roles = session.Get<IRoleRepository>();
            var role = await session.Context.Roles.AsTracking().SingleAsync();
            role.RemovePermission(Assert.Single(role.RolePermissions).Id);
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            var persisted = await books.GetAsync(book.Id);
            Assert.NotNull(persisted);
            Assert.Empty(persisted.Images);
            Assert.Equal("Hardcover", Assert.Single(persisted.Specifications).Value);
            var persistedUser = await users.GetAsync(user.Id);
            Assert.NotNull(persistedUser);
            Assert.Empty(persistedUser.Addresses); Assert.Empty(persistedUser.Roles);
            var persistedRole = await roles.GetAsync(role.Id);
            Assert.NotNull(persistedRole);
            Assert.Empty(persistedRole.RolePermissions);
            Assert.Equal(1, await session.Context.Books.CountAsync());
            Assert.Equal(1, await session.Context.Roles.CountAsync());
            Assert.Equal(1, await session.Context.Cities.CountAsync());
        }

        [SqlServerFact]
        public async Task Historical_order_values_survive_catalog_and_customer_updates()
        {
            await using var session = await _database.OpenSession();
            await FinancialGraph.Create(session, _database);
            var order = await session.Context.Orders.SingleAsync(x => x.PaymentReference != null);
            var book = await session.Get<IBookRepository>().GetTracking(_database.BookId);
            Assert.NotNull(book);
            book.Edit(session.Get<IBookDomainService>(), "Changed live title", "Changed", _database.CategoryId,
                _database.ChildId, _database.LeafId, book.Slug, SeoData.CreateEmpty());
            var user = await session.Get<IUserRepository>().GetTracking(_database.UserId);
            Assert.NotNull(user);
            user.EditAddress(new AddressDetails(_database.CityId, "1234567890", "Changed address", "09123456789", "Name", "Family", "1234567891"),
                Assert.Single(user.Addresses).Id);
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            var persisted = await session.Context.Orders.SingleAsync(x => x.Id == order.Id);
            Assert.Equal("Historical title", Assert.Single(persisted.OrderItems).Book.Title);
            Assert.Equal("Address", persisted.Address?.PostalAddress);
            Assert.Equal(12345.67m, persisted.Subtotal);
            Assert.Equal(100m, persisted.ShippingMethod?.ShippingCost);
            Assert.Equal(10m, persisted.Discount?.DiscountAmount);
            Assert.Equal(12435.67m, persisted.TotalPrice);
        }

        [SqlServerFact]
        public async Task Dapper_connections_are_independent_and_parameterized_reads_work_on_the_same_database()
        {
            using var scope = _database.CreateScope();
            var dapper = scope.ServiceProvider.GetRequiredService<DapperContext>();
            using var first = dapper.CreateConnection();
            using var second = dapper.CreateConnection();
            Assert.NotSame(first, second);
            Assert.Equal(System.Data.ConnectionState.Closed, first.State);
            var title = await first.QuerySingleAsync<string>("SELECT [Title] FROM [catalog].[Books] WHERE [Id]=@Id", new { Id = _database.BookId });
            Assert.Equal("Seed book", title);
            Assert.Null(await first.QuerySingleOrDefaultAsync<string>("SELECT [Title] FROM [catalog].[Books] WHERE [Slug]=@Slug",
                new { Slug = "'; DROP TABLE [catalog].[Books];--" }));
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            Assert.Equal(1, await context.Books.CountAsync());
        }
    }

    public class MigrationLifecycleTests : IAsyncLifetime
    {
        private readonly SqlTestDatabase _database = new();
        public Task InitializeAsync() => _database.InitializeAsync();
        public Task DisposeAsync() => _database.DisposeAsync();

        [SqlServerFact]
        public async Task Migration_can_roll_back_and_reapply_only_in_its_disposable_database()
        {
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            Assert.False(context.Database.HasPendingModelChanges());
            Assert.Equal(context.Database.GetMigrations().ToArray(), (await context.Database.GetAppliedMigrationsAsync()).ToArray());
            var migrator = context.GetService<IMigrator>();
            var blocked = await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() => migrator.MigrateAsync(Migration.InitialDatabase));
            Assert.Equal(51004, blocked.Number);
            Assert.Equal(1, await context.Authors.CountAsync());
            await context.Database.EnsureDeletedAsync();
            await migrator.MigrateAsync();
            await migrator.MigrateAsync(Migration.InitialDatabase);
            Assert.Empty(await context.Database.GetAppliedMigrationsAsync());
            await migrator.MigrateAsync();
            Assert.Equal(context.Database.GetMigrations().ToArray(), (await context.Database.GetAppliedMigrationsAsync()).ToArray());
            Assert.Empty(await context.Books.ToListAsync());
            Assert.False(context.Database.HasPendingModelChanges());
        }

        [SqlServerFact]
        public async Task Idempotent_script_can_be_replayed_and_legacy_schema_is_rejected_without_data_loss()
        {
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var script = context.GetService<IMigrator>().GenerateScript(options: MigrationsSqlGenerationOptions.Idempotent);
            var batches = System.Text.RegularExpressions.Regex.Split(script, @"^GO\s*$",
                System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            await context.Database.OpenConnectionAsync();
            try
            {
                for (var i = 0; i < 2; i++)
                    foreach (var batch in batches.Where(x => !string.IsNullOrWhiteSpace(x)))
                        await context.Database.ExecuteSqlRawAsync(batch);
            }
            finally { await context.Database.CloseConnectionAsync(); }
            Assert.Equal(1, await context.Books.CountAsync());
            await context.Database.ExecuteSqlRawAsync("DELETE FROM [__EFMigrationsHistory]");
            var error = await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() => context.Database.MigrateAsync());
            Assert.Equal(51000, error.Number);
            Assert.Equal(1, await context.Books.CountAsync());
        }
    }

    public class ModelContractTests
    {
        [Fact]
        public void Every_domain_root_is_mapped_and_read_only_collections_have_writable_backing_fields()
        {
            using var context = new ShopContext(new DbContextOptionsBuilder<ShopContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ModelOnly;Integrated Security=true").Options);
            var roots = typeof(Book).Assembly.GetTypes().Where(type => !type.IsAbstract && typeof(AggregateRoot).IsAssignableFrom(type)).ToArray();
            Assert.Equal(16, roots.Length);
            foreach (var root in roots)
            {
                var entity = context.Model.FindEntityType(root);
                Assert.NotNull(entity);
                Assert.NotNull(entity.FindPrimaryKey());
                Assert.Null(entity.FindNavigation(nameof(AggregateRoot.DomainEvents)));
                foreach (var navigation in entity.GetNavigations().Where(x => x.IsCollection))
                {
                    Assert.NotNull(navigation.FieldInfo);
                    Assert.NotEqual(PropertyAccessMode.Property, navigation.GetPropertyAccessMode());
                }
            }
            foreach (var property in context.Model.GetEntityTypes().SelectMany(x => x.GetProperties())
                         .Where(x => x.ClrType == typeof(decimal) || x.ClrType == typeof(decimal?)))
            { Assert.Equal(18, property.GetPrecision()); Assert.Equal(2, property.GetScale()); }
            Assert.Equal(QueryTrackingBehavior.NoTracking, context.ChangeTracker.QueryTrackingBehavior);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Shop.Infrastructure.Persistent.Ef;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class ExplicitOwnershipTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public ExplicitOwnershipTests(SqlTestDatabase database) => _database = database;

        [Fact]
        public void Every_owned_collection_uses_a_real_domain_property_for_its_owner_key()
        {
            using var context = new ShopContext(new DbContextOptionsBuilder<ShopContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ModelOnly;Integrated Security=true").Options);
            var owners = context.Model.GetEntityTypes().Select(x => x.FindOwnership())
                .OfType<Microsoft.EntityFrameworkCore.Metadata.IForeignKey>().Where(x => !x.IsUnique).ToArray();
            Assert.NotEmpty(owners);
            foreach (var ownership in owners)
                foreach (var property in ownership.Properties)
                {
                    Assert.False(property.IsShadowProperty(), ownership.DeclaringEntityType.Name + "." + property.Name);
                    var propertyInfo = property.PropertyInfo;
                    Assert.NotNull(propertyInfo);
                    Assert.False(propertyInfo.SetMethod?.IsPublic ?? false);
                }
        }

        [SqlServerFact]
        public async Task All_child_owner_properties_round_trip_after_reloading_the_graph()
        {
            await using var session = await _database.OpenSession();
            await FinancialGraph.Create(session, _database);
            var book = await session.Context.Books.SingleAsync();
            Assert.All(book.Authors, x => Assert.Equal(book.Id, x.BookId));
            Assert.Equal(book.Id, Assert.Single(book.Images).BookId);
            Assert.Equal(book.Id, Assert.Single(book.Specifications).BookId);
            var listing = await session.Context.Listings.SingleAsync();
            Assert.Equal(listing.Id, Assert.Single(listing.Reservations).ListingId);
            var wallet = await session.Context.WalletAccounts.SingleAsync();
            Assert.Equal(wallet.Id, Assert.Single(wallet.Entries).WalletAccountId);
            var wishlist = await session.Context.Wishlists.SingleAsync();
            Assert.Equal(wishlist.Id, Assert.Single(wishlist.Items).WishlistId);
            var order = await session.Context.Orders.SingleAsync(x => x.PaymentReference != null);
            Assert.Equal(order.Id, Assert.Single(order.OrderItems).OrderId);
            Assert.Equal(order.Id, Assert.Single(order.Shipments).OrderId);
            var user = await session.Context.Users.SingleAsync(x => x.Id == _database.UserId);
            Assert.Equal(user.Id, Assert.Single(user.Addresses).UserId);
            Assert.Equal(user.Id, Assert.Single(user.Roles).UserId);
            var role = await session.Context.Roles.SingleAsync();
            Assert.Equal(role.Id, Assert.Single(role.RolePermissions).RoleId);
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Generated_root_ids_propagate_to_real_child_properties_on_insert()
        {
            await using var session = await _database.OpenSession();
            var book = new Book(session.Get<IBookDomainService>(), "New book", "cover.jpg", "Description",
                _database.CategoryId, _database.ChildId, _database.LeafId, new Slug("explicit-owner-book"), SeoData.CreateEmpty());
            book.SetAuthors(new[] { _database.AuthorId });
            var wallet = new WalletAccount(_database.UserId);
            wallet.RequestDeposit(10000m, "Deposit");
            var wishlist = new Wishlist(_database.UserId);
            wishlist.Add(_database.BookId, null, null, null);
            var order = new Order(_database.UserId);
            order.AddItem(_database.ListingId, 100m, 1, FinancialGraph.Snapshot(_database));
            order.Checkout(new OrderAddress(new AddressDetails(_database.CityId, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891")),
                new ShippingMethod("Post", 10), SqlTestDatabase.Now, SqlTestDatabase.Now.AddMinutes(15));
            Assert.Equal(0, book.Authors[0].BookId);
            Assert.Equal(0, wallet.Entries[0].WalletAccountId);
            Assert.Equal(0, wishlist.Items[0].WishlistId);
            Assert.Equal(0, order.Shipments[0].OrderId);
            session.Context.AddRange(book, wallet, wishlist, order);
            await session.Context.SaveChangesAsync();
            Assert.True(book.Id > 0 && wallet.Id > 0 && wishlist.Id > 0 && order.Id > 0);
            Assert.Equal(book.Id, book.Authors[0].BookId);
            Assert.Equal(wallet.Id, wallet.Entries[0].WalletAccountId);
            Assert.Equal(wishlist.Id, wishlist.Items[0].WishlistId);
            Assert.Equal(order.Id, order.Shipments[0].OrderId);
            var listing = new Listing(_database.SellerId, _database.EditionId, 2, 100m, null, BookCondition.New, "New", null);
            listing.Activate(true);
            listing.Reserve(order.Id, 1, SqlTestDatabase.Now, SqlTestDatabase.Now.AddMinutes(15));
            Assert.Equal(0, listing.Reservations[0].ListingId);
            session.Context.Add(listing);
            await session.Context.SaveChangesAsync();
            Assert.Equal(listing.Id, listing.Reservations[0].ListingId);
            session.Context.ChangeTracker.Clear();
            Assert.Equal(book.Id, (await session.Context.Books.SingleAsync(x => x.Id == book.Id)).Authors[0].BookId);
        }
    }
}

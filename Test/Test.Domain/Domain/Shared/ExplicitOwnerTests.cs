using Common.Domain;
using NSubstitute;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Domain.Shared
{
    public class ExplicitOwnerTests
    {
        private static readonly DateTime Now = new(2026, 10, 17, 12, 0, 0, DateTimeKind.Utc);
        private static T WithId<T>(T entity, long id) where T : BaseEntity
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(entity, id);
            return entity;
        }

        [Fact]
        public void Book_sets_its_identity_on_all_child_entities_without_an_orm()
        {
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            var book = WithId(new Book(service, "Book", "cover.jpg", "Description", 1, 2, 3, new Slug("book"), SeoData.CreateEmpty()), 101);
            book.SetAuthors(new long[] { 1, 2 });
            book.AddImage(new BookImage("gallery.jpg", 0));
            book.SetSpecification(new() { new BookSpecification("Language", "Persian") });
            Assert.All(book.Authors, x => Assert.Equal(book.Id, x.BookId));
            Assert.Equal(book.Id, Assert.Single(book.Images).BookId);
            Assert.Equal(book.Id, Assert.Single(book.Specifications).BookId);
        }

        [Fact]
        public void Reservation_retains_the_listing_identity_when_renewed()
        {
            var listing = WithId(new Listing(1, 2, 3, 100m, null, BookCondition.New, "New", null), 202);
            listing.Activate(true);
            listing.Reserve(303, 1, Now, Now.AddMinutes(1));
            var reservation = Assert.Single(listing.Reservations);
            Assert.Equal(listing.Id, reservation.ListingId);
            listing.Reserve(303, 2, Now.AddMinutes(2), Now.AddMinutes(3));
            Assert.Same(reservation, Assert.Single(listing.Reservations));
            Assert.Equal(listing.Id, reservation.ListingId);
            Assert.Equal(303, reservation.OrderId);
            Assert.Equal(2, reservation.Quantity);
        }

        [Fact]
        public void Wallet_entries_and_wishlist_items_carry_their_root_identity()
        {
            var wallet = WithId(new WalletAccount(1), 404);
            var deposit = wallet.RequestDeposit(10000m, "Deposit");
            wallet.ConfirmDeposit(deposit, "deposit-ref", Now);
            wallet.Withdraw(1000m, "withdraw-ref", "Withdrawal", Now);
            Assert.Equal(2, wallet.Entries.Count);
            Assert.All(wallet.Entries, x => Assert.Equal(wallet.Id, x.WalletAccountId));
            var wishlist = WithId(new Wishlist(1), 505);
            wishlist.Add(1, null, null, null);
            Assert.Equal(wishlist.Id, Assert.Single(wishlist.Items).WishlistId);
        }

        [Fact]
        public void Order_items_and_shipments_carry_the_order_identity()
        {
            var order = WithId(new Order(1), 606);
            order.AddItem(1, 100m, 1, new PurchasedBook(1, 2, 3, "Book", null, "Publisher", null, "Shop",
                new Slug("book"), "cover.jpg", BookCondition.New, "New"));
            order.Checkout(new OrderAddress(new AddressDetails(1, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891")),
                new ShippingMethod("Post", 10), Now, Now.AddMinutes(15));
            Assert.Equal(order.Id, Assert.Single(order.OrderItems).OrderId);
            Assert.Equal(order.Id, Assert.Single(order.Shipments).OrderId);
        }

        [Fact]
        public void User_and_role_already_set_explicit_owner_ids_on_their_children()
        {
            var user = WithId(User.Register("owner@example.com", "hash", Substitute.For<IUserDomainService>()), 707);
            user.AddAddress(new AddressDetails(1, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891"));
            user.SetRole(new() { new UserRole(1) });
            Assert.Equal(user.Id, Assert.Single(user.Addresses).UserId);
            Assert.Equal(user.Id, Assert.Single(user.Roles).UserId);
            var role = WithId(new Role("Role", Substitute.For<IRoleDomainService>()), 808);
            role.AddPermission(new RolePermission(Permission.ManageCatalog));
            Assert.Equal(role.Id, Assert.Single(role.RolePermissions).RoleId);
        }

        [Fact]
        public void Unsaved_root_can_have_zero_owner_id_until_persistence_assigns_identity()
        {
            var wallet = new WalletAccount(1);
            wallet.RequestDeposit(10000m, "Deposit");
            Assert.Equal(0, wallet.Id);
            Assert.Equal(0, Assert.Single(wallet.Entries).WalletAccountId);
        }
    }
}

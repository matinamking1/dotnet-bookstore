using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Sales.Orders.Exceptions;
using Shop.Domain.Marketplace.Listings.Exceptions;
using Shop.Domain.Customers.Wallets.Exceptions;
using System.Collections.ObjectModel;
using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Catalog.Shared;
using NSubstitute;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Enums;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Test.Domain.Domain
{
    public class BookstoreRulesTests
    {
        private static readonly DateTime Now = new(2026, 10, 16, 12, 0, 0, DateTimeKind.Utc);
        private const string NationalCode = "1234567891"; // Synthetic checksum-valid test value.

        private static T Persisted<T>(T entity, long id) where T : BaseEntity
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(entity, id);
            return entity;
        }

        private static PurchasedBook Snapshot(long seller = 3) => new PurchasedBook(1, 2, seller, "Test book",
            "9780306406157", "Publisher", "Translator", "Shop", new Slug("test-book"), "cover.jpg", BookCondition.New, "New");

        private static Order Cart()
        {
            var order = Persisted(new Order(1), 10);
            order.AddItem(11, 1000m, 2, Snapshot());
            Persisted(order.OrderItems[0], 20);
            return order;
        }

        private static Listing Offer(int count = 3)
        {
            var listing = new Listing(3, 2, count, 1000m, null, BookCondition.New, "New", null);
            listing.Activate(true);
            return listing;
        }

        private static OrderAddress Address() => new OrderAddress(new AddressDetails(1, "1234567890", "Test address", "09123456789",
            "Name", "Family", NationalCode));

        [Fact]
        public void Open_cart_accepts_items_and_checkout_freezes_all_item_changes()
        {
            var order = Cart();
            Assert.Equal(2, order.ItemCount);
            order.Checkout(Address(), new ShippingMethod("Post", 100m), Now, Now.AddMinutes(15));
            Assert.Equal(OrderStatus.AwaitingPayment, order.Status);
            Assert.Equal(2100m, order.TotalPrice);
            Assert.Throws<OrderNotEditableDomainException>(() => order.AddItem(12, 1000m, 1, Snapshot()));
            Assert.Throws<OrderNotEditableDomainException>(() => order.ChangeCountItem(20, 3));
            Assert.Throws<OrderNotEditableDomainException>(() => order.RemoveItem(20));
            Assert.Throws<NotSupportedException>(() => ((IList<OrderItem>)order.OrderItems).Clear());
            Assert.Empty(typeof(OrderItem).GetMethods().Where(x => x.Name is "ChangeCount" or "SetPrice"));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Quantity_deltas_must_be_positive(int count)
        {
            var order = Cart();
            Assert.Throws<InvalidDomainException>(() => order.IncreaseCountItem(20, count));
            Assert.Throws<InvalidDomainException>(() => order.DecreaseCountItem(20, count));
            Assert.Equal(2, order.OrderItems[0].Count);
        }

        [Fact]
        public void Discount_cannot_make_items_or_total_negative()
        {
            var order = Cart();
            Assert.Throws<InvalidDomainException>(() => order.ApplyDiscount(new Discount("Coupon", 2001m)));
            order.ApplyDiscount(new Discount("Coupon", 1500m));
            Assert.Throws<InvalidDomainException>(() => order.ChangeCountItem(20, 1));
            Assert.Throws<InvalidDomainException>(() => order.RemoveItem(20));
            Assert.Equal(500m, order.TotalPrice);
            Assert.Throws<InvalidDomainException>(() => new Discount("Coupon", -1));
            Assert.Throws<InvalidDomainException>(() => new ShippingMethod("Post", -1));
        }

        [Fact]
        public void Checkout_requires_items_and_charges_shipping_per_seller()
        {
            Assert.Throws<InvalidDomainException>(() => new Order(1).Checkout(Address(), new ShippingMethod("Post", 100), Now, Now.AddMinutes(15)));
            var order = Cart();
            order.AddItem(12, 1000, 1, Snapshot(4));
            order.Checkout(Address(), new ShippingMethod("Post", 100), Now, Now.AddMinutes(15));
            Assert.Equal(2, order.Shipments.Count);
            Assert.Equal(3200m, order.TotalPrice);
        }

        [Fact]
        public void Payment_is_exact_and_idempotent_and_shipping_requires_payment()
        {
            var order = Cart();
            Assert.Throws<InvalidDomainException>(() => order.Ship(3, "track"));
            order.Checkout(Address(), new ShippingMethod("Post", 100), Now, Now.AddMinutes(15));
            Assert.Throws<PaymentAmountMismatchDomainException>(() => order.ConfirmPayment("pay", 1, Now));
            Assert.Throws<OrderNotPayableDomainException>(() => order.ConfirmPayment("pay", 2100, Now.AddMinutes(15)));
            order.ConfirmPayment("pay", 2100, Now);
            var version = order.Version;
            order.ConfirmPayment("pay", 2100, Now);
            Assert.Equal(version, order.Version);
            Assert.Throws<OrderNotPayableDomainException>(() => order.ConfirmPayment("other", 2100, Now));
            Assert.Throws<PaidOrderCancellationDomainException>(() => order.Cancel());
            order.Ship(3, "track");
            order.Deliver(3);
            Assert.Equal(OrderStatus.Delivered, order.Status);
        }

        [Fact]
        public void Reserving_last_copy_blocks_another_order_and_expired_stock_is_reusable()
        {
            var listing = Offer(1);
            listing.Reserve(10, 1, Now, Now.AddMinutes(15));
            Assert.Equal(0, listing.AvailableCount(Now));
            Assert.Throws<InsufficientStockDomainException>(() => listing.Reserve(20, 1, Now, Now.AddMinutes(15)));
            Assert.Throws<ListingReservedDomainException>(() => listing.Edit(1, 2000, 0, BookCondition.New, "New", null, Now));
            listing.Reserve(20, 1, Now.AddMinutes(15), Now.AddMinutes(30));
            Assert.Throws<ReservationNotFoundDomainException>(() => listing.CommitReservation(10, Now.AddMinutes(15)));
            listing.CommitReservation(20, Now.AddMinutes(16));
            Assert.Equal(0, listing.Count);
            Assert.Empty(listing.Reservations);
        }

        [Fact]
        public void Releasing_a_reservation_is_idempotent_and_cannot_increase_stock()
        {
            var listing = Offer(2);
            listing.Reserve(10, 2, Now, Now.AddMinutes(15));
            listing.Release(10);
            var version = listing.Version;
            listing.Release(10);
            Assert.Equal(version, listing.Version);
            Assert.Equal(2, listing.AvailableCount(Now));
        }

        [Fact]
        public void Listings_validate_used_copy_evidence_discount_and_zero_stock()
        {
            Assert.Throws<InvalidDomainException>(() => new Listing(1, 1, 1, 1000, null, BookCondition.Good, "Used", null));
            Assert.Throws<InvalidDomainException>(() => new Listing(1, 1, 1, 1000, 100, BookCondition.New, "New", null));
            var listing = new Listing(1, 1, 0, 1000, 10, BookCondition.Good, "Notes inside", "actual.jpg");
            Assert.Equal(900m, listing.SalePrice);
            Assert.Equal(0, listing.Count);
            Assert.Throws<InvalidDomainException>(() => listing.Activate(false));
            listing.Edit(2, 1000, 20, BookCondition.Good, "Notes inside", "actual.jpg", Now);
            Assert.Equal(800m, listing.SalePrice);
        }

        [Theory]
        [InlineData("978-0-306-40615-7", "9780306406157")]
        [InlineData("0-306-40615-2", "9780306406157")]
        [InlineData("080442957X", "9780804429573")]
        public void Isbn_validates_checksum_and_normalizes(string input, string expected) =>
            Assert.Equal(expected, BookEdition.NormalizeIsbn(input));

        [Theory]
        [InlineData("")]
        [InlineData("9780306406158")]
        [InlineData("123")]
        public void Invalid_isbn_is_rejected(string isbn) =>
            Assert.Throws<InvalidDomainException>(() => BookEdition.NormalizeIsbn(isbn));

        [Fact]
        public void Edition_allows_older_book_without_isbn_but_requires_valid_metadata()
        {
            var edition = new BookEdition(1, null, "Publisher", null, "fa", 1400, 1, 100, BookFormat.Hardcover);
            Assert.Null(edition.Isbn);
            Assert.Throws<InvalidDomainException>(() => edition.Edit(null, "Publisher", null, "fa", 1400, 1, 0, BookFormat.Hardcover));
            Assert.Equal(100, edition.PageCount);
        }

        [Fact]
        public void Editing_book_checks_new_normalized_slug_before_assigning()
        {
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            var book = new Book(service, "Book", "cover.jpg", "Description", 1, 2, 3, new Slug("old"), SeoData.CreateEmpty());
            service.SlugIsExist(new Slug("taken")).Returns(true);
            Assert.Throws<SlugIsDuplicateDomainException>(() => book.Edit(service, "New", "Description", 1, 2, 3, new Slug("Taken"), SeoData.CreateEmpty()));
            Assert.Equal("old", book.Slug.Value);
            Assert.Equal("Book", book.Title);
            service.SlugIsExist(new Slug("old")).Returns(true);
            book.Edit(service, "New", "Description", 1, 2, 3, new Slug("OLD"), SeoData.CreateEmpty());
            Assert.Equal("New", book.Title);
            var specifications = new List<BookSpecification> { new("Key", "Value") };
            book.SetSpecification(specifications);
            specifications.Clear();
            Assert.Single(book.Specifications);
            Assert.Throws<InvalidDomainException>(() => book.SetAuthors(new[] { 1L, 1L }));
        }

        [Fact]
        public void Editing_category_checks_duplicate_slug_without_corrupting_old_state()
        {
            var service = Substitute.For<ICategoryDomainService>();
            var category = new Category("Name", new Slug("old"), SeoData.CreateEmpty(), service);
            service.SlugIsExist(new Slug("taken")).Returns(true);
            Assert.Throws<SlugIsDuplicateDomainException>(() => category.Edit("Name", new Slug("taken"), SeoData.CreateEmpty(), service));
            Assert.Equal("old", category.Slug.Value);
        }

        [Fact]
        public void National_code_input_is_validated_in_seller_and_address()
        {
            Assert.True(NationalCode.IsValidNationalCode());
            Assert.False(((string?)null).IsValidNationalCode());
            Assert.False("0000000000".IsValidNationalCode());
            Assert.False("123".IsValidNationalCode());
            Assert.NotNull(Address());
            var service = Substitute.For<ISellerDomainService>();
            service.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            var seller = new Seller(NationalCode, 1, "Shop", service);
            Assert.Throws<InvalidDomainException>(() => seller.Edit("invalid", "Shop", service));
            Assert.Equal(NationalCode, seller.NationalCode);
        }

        [Fact]
        public void Edited_comment_returns_to_moderation_and_preserves_text()
        {
            var comment = new Comment(1, 1, "Original");
            Assert.Equal("Original", comment.Text);
            comment.ChangeStatus(CommentStatus.Accepted);
            comment.Edit("Changed");
            Assert.Equal("Changed", comment.Text);
            Assert.Equal(CommentStatus.Pending, comment.CommentStatus);
            Assert.Throws<InvalidDomainException>(() => comment.ChangeStatus((CommentStatus)100));
        }

        [Fact]
        public void Registration_supports_incomplete_profile_without_fake_required_values()
        {
            var user = User.Register("TEST@example.com", "hash", Substitute.For<IUserDomainService>());
            Assert.Equal("test@example.com", user.Email);
            Assert.Null(user.Name);
            Assert.Null(user.PhoneNumber);
            Assert.Equal("avatar.png", user.AvatarName);
        }

        [Fact]
        public void Wallet_confirmation_and_withdrawal_are_idempotent_and_balance_cannot_go_negative()
        {
            var account = new WalletAccount(1);
            var id = account.RequestDeposit(10000, "Deposit");
            Assert.Equal(0, account.Balance);
            account.ConfirmDeposit(id, "payment", Now);
            account.ConfirmDeposit(id, "payment", Now);
            Assert.Equal(10000, account.Balance);
            Assert.Throws<WalletReferenceConflictDomainException>(() => account.ConfirmDeposit(id, "other", Now));
            account.Withdraw(6000, "order-1", "Purchase", Now);
            account.Withdraw(6000, "order-1", "Purchase", Now);
            Assert.Equal(4000, account.Balance);
            Assert.Throws<InsufficientWalletBalanceDomainException>(() => account.Withdraw(4001, "order-2", "Purchase", Now));
            Assert.Throws<InvalidDomainException>(() => account.RequestDeposit(9999, "Deposit"));
            Assert.Throws<InvalidDomainException>(() => account.RequestDeposit(-1, "Deposit"));
        }
    }
}

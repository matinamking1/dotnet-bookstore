using Shop.Application.Sales.Orders.AddItem;
using Shop.Application.Sales.Orders.RemoveItem;
using Shop.Application.Sales.Orders.IncreaseItemQuantity;
using Shop.Application.Sales.Orders.DecreaseItemQuantity;
using Shop.Application.Sales.Orders.Checkout;
using Shop.Application.Sales.Orders.Cancel;
using Shop.Application.Sales.Orders.ExpireReservation;
using Shop.Application.Sales.Orders.ConfirmPayment;
using Shop.Application.Sales.Orders.Ship;
using Shop.Application.Sales.Orders.Deliver;
using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Sales.Orders.ConfirmPayment.Services;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Enums;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Policies;
using Shop.Domain.Sales.Orders.Repository;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Sales.Orders.Support
{
    internal sealed class OrderCommandTestContext
    {
        public IOrderRepository Orders { get; } = Substitute.For<IOrderRepository>();
        public IListingRepository Listings { get; } = Substitute.For<IListingRepository>();
        public ISellerRepository Sellers { get; } = Substitute.For<ISellerRepository>();
        public IBookEditionRepository Editions { get; } = Substitute.For<IBookEditionRepository>();
        public IBookRepository Books { get; } = Substitute.For<IBookRepository>();
        public IOrderPaymentVerifier Verifier { get; } = Substitute.For<IOrderPaymentVerifier>();
        public TimeProvider Time { get; } = Substitute.For<TimeProvider>();
        public DateTime Now { get; } = new(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
        public CheckoutPolicy Policy { get; } = new(new ShippingMethod("Post", 100m), TimeSpan.FromMinutes(15));
        public Listing Listing { get; }
        public Seller Seller { get; }
        public Book Book { get; }
        public BookEdition Edition { get; }

        public OrderCommandTestContext()
        {
            Time.GetUtcNow().Returns(new DateTimeOffset(Now));
            var sellerService = Substitute.For<ISellerDomainService>();
            sellerService.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            Seller = new Seller("1234567891", 7, "Bookshop", sellerService);
            SetId(Seller, 42);
            Seller.ChangeStatus(SellerStatus.Accepted);
            Sellers.GetAsync(42, Arg.Any<CancellationToken>()).Returns(Seller);
            Sellers.GetTracking(42, Arg.Any<CancellationToken>()).Returns(Seller);
            Listing = new Listing(42, 20, 10, 1000m, 10, BookCondition.New, "New book", null);
            SetId(Listing, 84);
            Listing.Activate(true);
            Listings.GetAsync(84, Arg.Any<CancellationToken>()).Returns(Listing);
            Listings.GetTracking(84, Arg.Any<CancellationToken>()).Returns(Listing);
            Edition = new BookEdition(10, null, "Publisher", null, "fa", 1400, 1, 100, BookFormat.Paperback);
            SetId(Edition, 20);
            Editions.GetAsync(20, Arg.Any<CancellationToken>()).Returns(Edition);
            var bookService = Substitute.For<IBookDomainService>();
            bookService.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            Book = new Book(bookService, "Book title", "book.jpg", "Description", 1, 2, 3, new Slug("book"),
                SeoData.CreateEmpty());
            SetId(Book, 10);
            Books.GetAsync(10, Arg.Any<CancellationToken>()).Returns(Book);
        }

        public PurchasedBook Snapshot() => new(Book.Id, Edition.Id, Seller.Id, Book.Title, Edition.Isbn,
            Edition.Publisher, Edition.Translator, Seller.ShopName, Book.Slug,
            Listing.ActualImageName ?? Book.ImageName,
            Listing.Condition, Listing.ConditionDescription);

        public OrderAddress Address() =>
            new(new AddressDetails(1, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891"));

        public Order ExistingOrder(string phase = "pending", bool secondSeller = false)
        {
            var order = new Order(7);
            SetId(order, 100);
            order.AddItem(84, Listing.SalePrice, 2, Snapshot());
            SetId(order.OrderItems[0], 8);
            if (secondSeller) AddSecondSeller(order);
            if (phase != "pending")
            {
                order.Checkout(Address(), Policy.PerSellerShipping, Now, Now + Policy.ReservationDuration);
                Listing.Reserve(100, 2, Now, Now + Policy.ReservationDuration);
            }

            if (phase is "paid" or "shipped" or "delivered")
            {
                order.ConfirmPayment("verified-reference", order.TotalPrice, Now);
                Listing.CommitReservation(100, Now);
            }

            if (phase is "shipped" or "delivered") order.Ship(42, "tracking-code");
            if (phase == "delivered") order.Deliver(42);
            Orders.CurrentOrderBy(7, Arg.Any<CancellationToken>()).Returns(order);
            Orders.GetTracking(100, Arg.Any<CancellationToken>()).Returns(order);
            Verifier.Verify(100, "verified-reference", Arg.Any<CancellationToken>())
                .Returns(new VerifiedOrderPayment(100, "verified-reference", order.TotalPrice, "IRR"));
            return order;
        }

        public Listing AddSecondSeller(Order order)
        {
            var service = Substitute.For<ISellerDomainService>();
            service.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            var seller = new Seller("9876543210", 9, "Second shop", service);
            SetId(seller, 43);
            seller.ChangeStatus(SellerStatus.Accepted);
            Sellers.GetAsync(43, Arg.Any<CancellationToken>()).Returns(seller);
            Sellers.GetTracking(43, Arg.Any<CancellationToken>()).Returns(seller);
            var listing = new Listing(43, 20, 10, 1000m, null, BookCondition.New, "New book", "actual.jpg");
            SetId(listing, 85);
            listing.Activate(true);
            Listings.GetAsync(85, Arg.Any<CancellationToken>()).Returns(listing);
            Listings.GetTracking(85, Arg.Any<CancellationToken>()).Returns(listing);
            order.AddItem(85, listing.SalePrice, 1, new PurchasedBook(10, 20, 43, "Book title", null, "Publisher", null,
                seller.ShopName, Book.Slug, "actual.jpg", listing.Condition, listing.ConditionDescription));
            SetId(order.OrderItems.Last(), 9);
            return listing;
        }

        public void AssertNoCalls()
        {
            FluentAssertions.AssertionExtensions.Should(Orders.ReceivedCalls()).BeEmpty();
            FluentAssertions.AssertionExtensions.Should(Listings.ReceivedCalls()).BeEmpty();
            FluentAssertions.AssertionExtensions.Should(Sellers.ReceivedCalls()).BeEmpty();
            FluentAssertions.AssertionExtensions.Should(Editions.ReceivedCalls()).BeEmpty();
            FluentAssertions.AssertionExtensions.Should(Books.ReceivedCalls()).BeEmpty();
            FluentAssertions.AssertionExtensions.Should(Verifier.ReceivedCalls()).BeEmpty();
        }

        public static void SetId(BaseEntity entity, long id)
        {
            var identity = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id)) ??
                           throw new InvalidOperationException("Identity missing.");
            identity.SetValue(entity, id);
        }

        public AddOrderItemCommandHandler AddItemHandler() => new(Orders, Listings, Editions, Books, Sellers, Time);
        public RemoveOrderItemCommandHandler RemoveItemHandler() => new(Orders);

        public IncreaseOrderItemQuantityCommandHandler IncreaseItemQuantityHandler() =>
            new(Orders, Listings, Sellers, Time);

        public DecreaseOrderItemQuantityCommandHandler DecreaseItemQuantityHandler() => new(Orders);
        public CheckoutOrderCommandHandler CheckoutHandler() => new(Orders, Listings, Sellers, Policy, Time);
        public CancelOrderCommandHandler CancelHandler() => new(Orders, Listings, Time);
        public ExpireOrderReservationCommandHandler ExpireReservationHandler() => new(Orders, Listings, Time);
        public ConfirmOrderPaymentCommandHandler ConfirmPaymentHandler() => new(Orders, Listings, Verifier, Time);
        public ShipOrderCommandHandler ShipHandler() => new(Orders, Sellers);
        public DeliverOrderCommandHandler DeliverHandler() => new(Orders, Sellers);

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Orders);
            services.AddSingleton(Listings);
            services.AddSingleton(Sellers);
            services.AddSingleton(Editions);
            services.AddSingleton(Books);
            services.AddSingleton(Verifier);
            services.AddSingleton(Time);
            services.AddSingleton(Policy);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}
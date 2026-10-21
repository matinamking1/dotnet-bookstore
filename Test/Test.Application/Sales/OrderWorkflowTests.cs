using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Common.Application;
using Common.Domain;
using NSubstitute;
using Shop.Application.Sales.Orders.Checkout;
using Shop.Application.Sales.Orders.Payments;
using Shop.Application.Sales.Orders.Cancel;
using Shop.Application.Sales.Orders.IncreaseItemQuantity;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Sales.Orders.Repository;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders.Policies;
using Shop.Application.Sales.Orders.Payments.Services;

namespace Test.Application.Sales
{
    public class OrderWorkflowTests
    {
        private static readonly DateTime Now = new(2026, 10, 16, 12, 0, 0, DateTimeKind.Utc);
        private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
        private readonly IListingRepository _listings = Substitute.For<IListingRepository>();
        private readonly ISellerRepository _sellers = Substitute.For<ISellerRepository>();
        private readonly IOrderPaymentVerifier _gateway = Substitute.For<IOrderPaymentVerifier>();
        private static readonly CheckoutPolicy Policy = new(new ShippingMethod("Post", 0), TimeSpan.FromMinutes(15));
        private sealed class Clock : TimeProvider { public override DateTimeOffset GetUtcNow() => new(Now); }
        private static T Id<T>(T entity, long id) where T : BaseEntity
        { typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(entity, id); return entity; }

        private Order Cart()
        {
            var order = Id(new Order(1), 10);
            order.AddItem(11, 100m, 1, new PurchasedBook(1, 2, 3, "Book", null, "Publisher", null,
                "Shop", new Slug("book"), "cover.jpg", BookCondition.New, "New"));
            _orders.GetTracking(10).Returns(order);
            return order;
        }
        private Listing Listing()
        {
            var listing = Id(new Listing(3, 2, 1, 100, null, BookCondition.New, "New", null), 11);
            listing.Activate(true);
            _listings.GetTracking(11).Returns(listing);
            return listing;
        }
        private Seller Seller()
        {
            var service = Substitute.For<ISellerDomainService>();
            service.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            var seller = Id(new Seller("1234567891", 99, "Shop", service), 3);
            seller.ChangeStatus(SellerStatus.Accepted);
            _sellers.GetTracking(3).Returns(seller);
            return seller;
        }
        private static CheckoutOrderCommand Checkout(long user = 1) => new(user, 10, 1, "1234567890", "Address",
            "09123456789", "Name", "Family", "1234567891");
        private CheckoutOrderCommandHandler CheckoutHandler() => new(_orders, _listings, _sellers, Policy, new Clock());
        private ConfirmOrderPaymentCommandHandler PaymentHandler() => new(_orders, _listings, _gateway, new Clock());

        [Fact]
        public async Task Checkout_reserves_stock_and_saves_once_with_the_seller_concurrency_change()
        {
            var order = Cart(); var listing = Listing(); var seller = Seller(); var version = seller.Version;
            var result = await CheckoutHandler().Handle(Checkout(), default);
            Assert.Equal(OperationResultStatus.Success, result.Status);
            Assert.Equal(OrderStatus.AwaitingPayment, order.Status);
            Assert.Equal(10L, Assert.Single(listing.Reservations).OrderId);
            Assert.Equal(version + 1, seller.Version);
            await _orders.Received(1).Save();
            await _listings.DidNotReceive().Save();
            await _sellers.DidNotReceive().Save();
        }

        [Fact]
        public async Task Wrong_customer_cannot_checkout_or_create_a_reservation()
        {
            var order = Cart();
            var result = await CheckoutHandler().Handle(Checkout(2), default);
            Assert.Equal(OperationResultStatus.NotFound, result.Status);
            Assert.Equal(OrderStatus.Pending, order.Status);
            await _orders.DidNotReceive().Save();
            await _listings.DidNotReceive().GetTracking(Arg.Any<long>());
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Changed_price_or_unaccepted_seller_rejects_checkout_without_mutation(bool changePrice)
        {
            var order = Cart(); var listing = Listing(); var seller = Seller();
            if (changePrice) listing.Edit(1, 101, null, BookCondition.New, "New", null, Now);
            else seller.ChangeStatus(SellerStatus.Now);
            var result = await CheckoutHandler().Handle(Checkout(), default);
            Assert.Equal(OperationResultStatus.Error, result.Status);
            Assert.Equal(OrderStatus.Pending, order.Status);
            Assert.Empty(listing.Reservations);
            await _orders.DidNotReceive().Save();
        }

        [Theory]
        [InlineData(10, "pay", "USD")]
        [InlineData(20, "pay", "IRR")]
        [InlineData(10, "other", "IRR")]
        public async Task Unbound_gateway_response_is_rejected_before_loading_order(long orderId, string reference, string currency)
        {
            _gateway.Verify(10, "pay", Arg.Any<CancellationToken>()).Returns(new VerifiedOrderPayment(orderId, reference, 100, currency));
            var result = await PaymentHandler().Handle(new(10, "pay"), default);
            Assert.Equal(OperationResultStatus.Error, result.Status);
            await _orders.DidNotReceive().GetTracking(Arg.Any<long>());
            await _orders.DidNotReceive().Save();
        }

        [Fact]
        public async Task Missing_reservation_does_not_mark_tracked_order_as_paid()
        {
            var order = Cart(); Listing();
            order.Checkout(new OrderAddress(new AddressDetails(1, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891")),
                Policy.PerSellerShipping, Now, Now.AddMinutes(15));
            _gateway.Verify(10, "pay", Arg.Any<CancellationToken>()).Returns(new VerifiedOrderPayment(10, "pay", 100, "IRR"));
            var version = order.Version;
            var result = await PaymentHandler().Handle(new(10, "pay"), default);
            Assert.Equal(OperationResultStatus.Error, result.Status);
            Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
            Assert.Equal(version, order.Version);
            await _orders.DidNotReceive().Save();
        }

        [Fact]
        public async Task Verified_payment_replay_consumes_stock_and_saves_only_once()
        {
            var order = Cart(); var listing = Listing(); Seller();
            await CheckoutHandler().Handle(Checkout(), default);
            _orders.ClearReceivedCalls();
            using var source = new CancellationTokenSource();
            _gateway.Verify(10, "pay", source.Token).Returns(new VerifiedOrderPayment(10, "pay", 100, "IRR"));
            _orders.GetTracking(10, source.Token).Returns(order);
            _listings.GetTracking(11, source.Token).Returns(listing);
            await PaymentHandler().Handle(new(10, "pay"), source.Token);
            await PaymentHandler().Handle(new(10, "pay"), source.Token);
            Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
            Assert.Equal(0, listing.Count);
            await _orders.Received(1).Save(source.Token);
            await _gateway.Received(2).Verify(10, "pay", source.Token);
        }

        [Fact]
        public async Task Save_failure_is_propagated_without_claiming_success()
        {
            Cart(); Listing(); Seller();
            _orders.Save().Returns(Task.FromException<long>(new InvalidOperationException("storage failure")));
            await Assert.ThrowsAsync<InvalidOperationException>(() => CheckoutHandler().Handle(Checkout(), default));
        }

        [Fact]
        public async Task Increasing_cart_quantity_cannot_exceed_available_stock()
        {
            //Arrange
            var order = Cart(); var listing = Listing(); var seller = Seller();
            _orders.CurrentOrderBy(1).Returns(order);
            _listings.GetAsync(11).Returns(listing);
            _sellers.GetAsync(3).Returns(seller);
            Id(order.OrderItems[0], 20);
            var handler = new IncreaseOrderItemQuantityCommandHandler(_orders, _listings, _sellers, new Clock());
            //Acct
            var result = await handler.Handle(new IncreaseOrderItemQuantityCommand { UserId = 1, ItemId = 20, Count = 1 }, default);
            //Assert
            Assert.Equal(OperationResultStatus.Error, result.Status);
            Assert.Equal(1, order.OrderItems[0].Count);
            await _orders.DidNotReceive().Save();
        }

        [Fact]
        public async Task Cancel_replay_releases_stock_and_saves_only_once()
        {
            var order = Cart(); var listing = Listing(); Seller();
            await CheckoutHandler().Handle(Checkout(), default);
            _orders.ClearReceivedCalls();
            var handler = new CancelOrderCommandHandler(_orders, _listings, new Clock());
            await handler.Handle(new CancelOrderCommand(1, 10), default);
            await handler.Handle(new CancelOrderCommand(1, 10), default);
            Assert.Equal(OrderStatus.Rejected, order.Status);
            Assert.Empty(listing.Reservations);
            await _orders.Received(1).Save();
        }
    }
}

using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Sales.Orders.Exceptions;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;
using Test.Domain.Domain.Sales.Orders.Builder;

namespace Test.Domain.Domain.Sales.Orders
{
    public class OrderTests
    {
        private static readonly DateTime Now = new(2026, 10, 20, 12, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Constructor_ShouldCreateEmptyPendingCart()
        {
            //Arrange
            var start = DateTime.UtcNow;

            //Acct
            var order = new OrderBuilder().Build();

            //Assert
            Assert.Equal(1L, order.UserId);
            Assert.Equal(0L, order.Id);
            Assert.Equal(OrderStatus.Pending, order.Status);
            Assert.Equal(PaymentStatus.NotStarted, order.PaymentStatus);
            Assert.Empty(order.OrderItems);
            Assert.Empty(order.Shipments);
            Assert.Null(order.Address);
            Assert.Null(order.Discount);
            Assert.Null(order.ShippingMethod);
            Assert.Null(order.PaymentReference);
            Assert.Null(order.ReservationExpiresAt);
            Assert.Null(order.UpdatedAt);
            Assert.Equal(0L, order.Version);
            Assert.Equal(0, order.ItemCount);
            Assert.Equal(0m, order.Subtotal);
            Assert.Equal(0m, order.TotalPrice);
            Assert.InRange(order.CreatedAt, start, DateTime.UtcNow);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(-1L)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectInvalidUserId(long id)
        {
            //Arrange
            var builder = new OrderBuilder().SetUserId(id);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void AddItem_ShouldCreateOwnedItemAndUpdateTotals()
        {
            //Arrange
            var order = new OrderBuilder().SetUserId(42).Build();
            SetId(order, 12);
            var book = Book();
            var start = DateTime.UtcNow;

            //Acct
            order.AddItem(5, 100m, 2, book);

            //Assert
            var item = Assert.Single(order.OrderItems);
            Assert.Equal(12L, item.OrderId);
            Assert.Equal(5L, item.ListingId);
            Assert.Equal(book, item.Book);
            Assert.Equal(100m, item.Price);
            Assert.Equal(2, item.Count);
            Assert.Equal(200m, item.TotalPrice);
            Assert.Equal(200m, order.Subtotal);
            Assert.Equal(200m, order.TotalPrice);
            Assert.Equal(2, order.ItemCount);
            Assert.Equal(1L, order.Version);
            Assert.NotNull(order.UpdatedAt);
            Assert.InRange(order.UpdatedAt.Value, start, DateTime.UtcNow);
        }

        [Fact]
        public void AddItem_ShouldMergeSameListingWithEquivalentSnapshot()
        {
            //Arrange
            var order = Cart();
            var item = Assert.Single(order.OrderItems);
            var version = order.Version;

            //Acct
            order.AddItem(1, 100m, 3, Book());

            //Assert
            Assert.Same(item, Assert.Single(order.OrderItems));
            Assert.Equal(5, item.Count);
            Assert.Equal(500m, order.Subtotal);
            Assert.Equal(version + 1, order.Version);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AddItem_ShouldRejectChangedPriceOrSnapshot(bool changedPrice)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.AddItem(1, changedPrice ? 101m : 100m, 1, changedPrice ? Book() : Book(2));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void AddItem_ShouldRejectNullSnapshot()
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.AddItem(2, 100m, 1, null!);

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(-1L)]
        public void AddItem_ShouldRejectInvalidListingId(long id)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.AddItem(id, 100m, 1, Book());

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void AddItem_ShouldRejectInvalidQuantity(int count)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.AddItem(2, 100m, count, Book());

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        public static TheoryData<decimal> InvalidPrices => new()
        {
            0m, -1m, 0.001m, 10000000000000000m
        };

        [Theory]
        [MemberData(nameof(InvalidPrices))]
        public void AddItem_ShouldRejectInvalidPrice(decimal price)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.AddItem(2, price, 1, Book());

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AddItem_ShouldRejectAggregateQuantityOverflow(bool sameListing)
        {
            //Arrange
            var order = new OrderBuilder().Build();
            order.AddItem(1, 0.01m, int.MaxValue, Book());
            var before = Snapshot(order);

            //Acct
            Action action = () => order.AddItem(sameListing ? 1 : 2, 0.01m, 1, Book());

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void AddItem_ShouldRejectSubtotalOverflow()
        {
            //Arrange
            var order = new OrderBuilder().Build();
            order.AddItem(1, 9999999999999999.99m, 1, Book());
            var before = Snapshot(order);

            //Acct
            Action action = () => order.AddItem(2, 0.01m, 1, Book());

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void AddItem_ShouldRejectItemTotalOverflow()
        {
            //Arrange
            var order = new OrderBuilder().Build();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.AddItem(1, 9999999999999999.99m, 2, Book());

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void AddItem_ShouldKeepDistinctListingsSeparate()
        {
            //Arrange
            var order = Cart();

            //Acct
            order.AddItem(2, 50m, 3, Book());

            //Assert
            Assert.Equal(2, order.OrderItems.Count);
            Assert.Equal(5, order.ItemCount);
            Assert.Equal(350m, order.Subtotal);
        }

        [Fact]
        public void RemoveItem_ShouldRemoveOnlyRequestedItemAndUpdateTotals()
        {
            //Arrange
            var order = Cart();
            order.AddItem(2, 50m, 1, Book(2));
            SetId(order.OrderItems[1], 2);
            var remaining = order.OrderItems[1];
            var version = order.Version;

            //Acct
            order.RemoveItem(0);

            //Assert
            Assert.Same(remaining, Assert.Single(order.OrderItems));
            Assert.Equal(50m, order.TotalPrice);
            Assert.Equal(1, order.ItemCount);
            Assert.Equal(version + 1, order.Version);
        }

        [Fact]
        public void RemoveItem_ShouldRejectMissingItem()
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.RemoveItem(99);

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void ChangeCountItem_ShouldRejectMissingItem()
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ChangeCountItem(99, 2);

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void IncreaseCountItem_ShouldRejectMissingItem()
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.IncreaseCountItem(99, 2);

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void DecreaseCountItem_ShouldRejectMissingItem()
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.DecreaseCountItem(99, 1);

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void RemoveItem_ShouldRejectRemovalThatWouldInvalidateDiscount()
        {
            //Arrange
            var order = Cart();
            order.ApplyDiscount(new Discount("Offer", 1m));
            var before = Snapshot(order);

            //Acct
            Action action = () => order.RemoveItem(0);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void RemoveItem_ShouldAllowEmptyingCartAfterRemovingDiscount()
        {
            //Arrange
            var order = Cart();
            order.ApplyDiscount(new Discount("Offer", 1m));
            order.ApplyDiscount(null);

            //Acct
            order.RemoveItem(0);

            //Assert
            Assert.Empty(order.OrderItems);
            Assert.Equal(0m, order.TotalPrice);
        }

        [Fact]
        public void ChangeCountItem_ShouldUpdateQuantityTotalsAndVersion()
        {
            //Arrange
            var order = Cart();
            var version = order.Version;

            //Acct
            order.ChangeCountItem(0, 5);

            //Assert
            Assert.Equal(5, Assert.Single(order.OrderItems).Count);
            Assert.Equal(5, order.ItemCount);
            Assert.Equal(500m, order.Subtotal);
            Assert.Equal(version + 1, order.Version);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void ChangeCountItem_ShouldRejectNonPositiveQuantity(int count)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ChangeCountItem(0, count);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void IncreaseCountItem_ShouldUpdateQuantityTotalsAndVersion()
        {
            //Arrange
            var order = Cart();
            var version = order.Version;

            //Acct
            order.IncreaseCountItem(0, 3);

            //Assert
            Assert.Equal(5, Assert.Single(order.OrderItems).Count);
            Assert.Equal(5, order.ItemCount);
            Assert.Equal(500m, order.Subtotal);
            Assert.Equal(version + 1, order.Version);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void IncreaseCountItem_ShouldRejectNonPositiveQuantity(int count)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.IncreaseCountItem(0, count);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void DecreaseCountItem_ShouldUpdateQuantityTotalsAndVersion()
        {
            //Arrange
            var order = Cart();
            var version = order.Version;

            //Acct
            order.DecreaseCountItem(0, 1);

            //Assert
            Assert.Equal(1, Assert.Single(order.OrderItems).Count);
            Assert.Equal(1, order.ItemCount);
            Assert.Equal(100m, order.Subtotal);
            Assert.Equal(version + 1, order.Version);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DecreaseCountItem_ShouldRejectNonPositiveQuantity(int count)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.DecreaseCountItem(0, count);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        public void DecreaseCountItem_ShouldRejectZeroOrNegativeResult(int count)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.DecreaseCountItem(0, count);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void ChangeCountItem_ShouldRejectQuantityOverflowAcrossItems()
        {
            //Arrange
            var order = new OrderBuilder().Build();
            order.AddItem(1, 0.01m, int.MaxValue - 1, Book());
            order.AddItem(2, 0.01m, 1, Book());
            SetId(order.OrderItems[1], 2);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ChangeCountItem(2, 2);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void IncreaseCountItem_ShouldRejectIntegerOverflow()
        {
            //Arrange
            var order = new OrderBuilder().Build();
            order.AddItem(1, 0.01m, int.MaxValue, Book());
            var before = Snapshot(order);

            //Acct
            Action action = () => order.IncreaseCountItem(0, 1);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void ChangeCountItem_ShouldRejectMonetaryOverflow()
        {
            //Arrange
            var order = new OrderBuilder().Build();
            order.AddItem(1, 9999999999999999.99m, 1, Book());
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ChangeCountItem(0, 2);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void ChangeCountItem_ShouldRejectQuantityReductionBelowDiscount()
        {
            //Arrange
            var order = Cart();
            order.ApplyDiscount(new Discount("Offer", 150m));
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ChangeCountItem(0, 1);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void ApplyDiscount_ShouldSetReplaceAndRemoveDiscount()
        {
            //Arrange
            var order = Cart();
            order.ApplyDiscount(new Discount("First", 10m));
            var discount = new Discount("Second", 200m);
            var version = order.Version;

            //Acct
            order.ApplyDiscount(discount);

            //Assert
            Assert.Equal(discount, order.Discount);
            Assert.Equal(0m, order.TotalPrice);
            Assert.Equal(version + 1, order.Version);

            //Acct
            order.ApplyDiscount(null);

            //Assert
            Assert.Null(order.Discount);
            Assert.Equal(200m, order.TotalPrice);
            Assert.Equal(version + 2, order.Version);
        }

        [Fact]
        public void ApplyDiscount_ShouldRejectDiscountAboveSubtotal()
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ApplyDiscount(new Discount("Offer", 201m));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Checkout_ShouldRejectEmptyCart()
        {
            //Arrange
            var order = new OrderBuilder().Build();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Checkout(Address(), Shipping(), Now, Now.AddMinutes(10));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Checkout_ShouldRejectNonFutureExpiry(int minutes)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Checkout(Address(), Shipping(), Now, Now.AddMinutes(minutes));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Checkout_ShouldRejectNullAddressOrShipping(bool nullAddress)
        {
            //Arrange
            var order = Cart();
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Checkout(nullAddress ? null! : Address(), nullAddress ? Shipping() : null!, Now,
                Now.AddMinutes(10));

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Checkout_ShouldCopyAddressAndCalculateOneShipmentPerSeller()
        {
            //Arrange
            var order = Cart();
            SetId(order, 42);
            order.AddItem(2, 50m, 1, Book());
            order.AddItem(3, 75m, 2, Book(2));
            order.ApplyDiscount(new Discount("Offer", 20m));
            var address = Address();
            var shipping = Shipping();
            var version = order.Version;

            //Acct
            order.Checkout(address, shipping, Now, Now.AddMinutes(10));

            //Assert
            Assert.Equal(OrderStatus.AwaitingPayment, order.Status);
            Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
            Assert.Equal(address, order.Address);
            Assert.NotSame(address, order.Address);
            Assert.NotSame(shipping, order.ShippingMethod);
            Assert.Equal(20m, order.ShippingMethod!.ShippingCost);
            Assert.Equal(shipping.ShippingType, order.ShippingMethod.ShippingType);
            Assert.Equal(2, order.Shipments.Count);
            Assert.Equal(new long[] { 1, 2 }, order.Shipments.Select(x => x.SellerId));
            Assert.All(order.Shipments, x =>
            {
                Assert.Equal(42L, x.OrderId);
                Assert.Equal(10m, x.ShippingCost);
                Assert.Equal(ShipmentStatus.Pending, x.Status);
            });
            Assert.Equal(400m, order.Subtotal);
            Assert.Equal(400m, order.TotalPrice);
            Assert.Equal(Now.AddMinutes(10), order.ReservationExpiresAt);
            Assert.Equal(version + 1, order.Version);
        }

        [Fact]
        public void Checkout_ShouldRejectZeroPayableTotal()
        {
            //Arrange
            var order = Cart();
            order.ApplyDiscount(new Discount("Offer", 200m));
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Checkout(Address(), new ShippingMethod("Free", 0), Now, Now.AddMinutes(10));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Checkout_ShouldRejectTotalOverflow()
        {
            //Arrange
            var order = new OrderBuilder().Build();
            order.AddItem(1, 9999999999999999.99m, 1, Book());
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Checkout(Address(), Shipping(), Now, Now.AddMinutes(10));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        public static IEnumerable<object[]> ClosedCartMutations() =>
            from state in new[]
            {
                OrderStatus.AwaitingPayment, OrderStatus.Finally, OrderStatus.Rejected,
                OrderStatus.Shipping, OrderStatus.Delivered
            }
            from operation in Enumerable.Range(0, 8)
            select new object[] { state, operation };

        [Theory]
        [MemberData(nameof(ClosedCartMutations))]
        public void CartMutation_ShouldRejectEveryClosedOrderState(OrderStatus state, int operation)
        {
            //Arrange
            var order = AtState(state);
            var before = Snapshot(order);

            //Acct
            Action action = () => MutateCart(order, operation);

            //Assert
            Assert.Throws<OrderNotEditableDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void ConfirmPayment_ShouldRecordNormalizedReferenceAndMarkOrderPaid()
        {
            //Arrange
            var order = AtState(OrderStatus.AwaitingPayment);
            var version = order.Version;

            //Acct
            order.ConfirmPayment("  payment-1  ", order.TotalPrice, Now);

            //Assert
            Assert.Equal("payment-1", order.PaymentReference);
            Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
            Assert.Equal(OrderStatus.Finally, order.Status);
            Assert.True(order.HasPayment("payment-1", order.TotalPrice));
            Assert.Equal(version + 1, order.Version);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t")]
        public void ConfirmPayment_ShouldRejectInvalidReference(string? reference)
        {
            //Arrange
            var order = AtState(OrderStatus.AwaitingPayment);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ConfirmPayment(reference!, order.TotalPrice, Now);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void ConfirmPayment_ShouldRejectOverlongReference()
        {
            //Arrange
            var order = AtState(OrderStatus.AwaitingPayment);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ConfirmPayment(new string('a', 151), order.TotalPrice, Now);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void ConfirmPayment_ShouldAcceptMaximumReferenceLength()
        {
            //Arrange
            var order = AtState(OrderStatus.AwaitingPayment);
            var reference = new string('a', 150);

            //Acct
            order.ConfirmPayment(reference, order.TotalPrice, Now);

            //Assert
            Assert.Equal(reference, order.PaymentReference);
            Assert.Equal(PaymentStatus.Paid, order.PaymentStatus);
        }

        [Theory]
        [InlineData(10)]
        [InlineData(11)]
        public void ConfirmPayment_ShouldRejectExpiredReservation(int minutes)
        {
            //Arrange
            var order = AtState(OrderStatus.AwaitingPayment);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ConfirmPayment("payment", order.TotalPrice, Now.AddMinutes(minutes));

            //Assert
            Assert.Throws<OrderNotPayableDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(1)]
        public void ConfirmPayment_ShouldRejectMismatchedAmount(int difference)
        {
            //Arrange
            var order = AtState(OrderStatus.AwaitingPayment);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ConfirmPayment("payment", order.TotalPrice + difference, Now);

            //Assert
            Assert.Throws<PaymentAmountMismatchDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(OrderStatus.Pending)]
        [InlineData(OrderStatus.Rejected)]
        public void ConfirmPayment_ShouldRejectPendingOrCancelledOrder(OrderStatus state)
        {
            //Arrange
            var order = AtState(state);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ConfirmPayment("payment", order.TotalPrice, Now);

            //Assert
            Assert.Throws<OrderNotPayableDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(OrderStatus.Finally)]
        [InlineData(OrderStatus.Shipping)]
        [InlineData(OrderStatus.Delivered)]
        public void ConfirmPayment_ShouldBeIdempotentForVerifiedPaymentEvenAfterExpiry(OrderStatus state)
        {
            //Arrange
            var order = AtState(state);
            var before = Snapshot(order);

            //Acct
            order.ConfirmPayment(" payment-1 ", order.TotalPrice, Now.AddDays(1));

            //Assert
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void ConfirmPayment_ShouldRejectDifferentPaymentForAlreadyPaidOrder()
        {
            //Arrange
            var order = AtState(OrderStatus.Finally);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.ConfirmPayment("different", order.TotalPrice, Now);

            //Assert
            Assert.Throws<OrderNotPayableDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData("payment-1", 210, true)]
        [InlineData("other", 210, false)]
        [InlineData("payment-1", 211, false)]
        public void HasPayment_ShouldMatchReferenceAndAmountWithoutChangingState(string reference, decimal amount,
            bool expected)
        {
            //Arrange
            var order = AtState(OrderStatus.Finally);
            var before = Snapshot(order);

            //Acct
            var result = order.HasPayment(reference, amount);

            //Assert
            Assert.Equal(expected, result);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void HasPayment_ShouldReturnFalseBeforeConfirmation()
        {
            //Arrange
            var order = AtState(OrderStatus.AwaitingPayment);

            //Acct
            var result = order.HasPayment("payment-1", order.TotalPrice);

            //Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(OrderStatus.Pending)]
        [InlineData(OrderStatus.AwaitingPayment)]
        public void Cancel_ShouldRejectUnpaidOrderAndIncrementVersion(OrderStatus state)
        {
            //Arrange
            var order = AtState(state);
            var version = order.Version;

            //Acct
            order.Cancel();

            //Assert
            Assert.Equal(OrderStatus.Rejected, order.Status);
            Assert.Equal(PaymentStatus.NotStarted, order.PaymentStatus);
            Assert.Equal(version + 1, order.Version);
        }

        [Fact]
        public void Cancel_ShouldBeIdempotent()
        {
            //Arrange
            var order = AtState(OrderStatus.Rejected);
            var before = Snapshot(order);

            //Acct
            order.Cancel();

            //Assert
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(OrderStatus.Finally)]
        [InlineData(OrderStatus.Shipping)]
        [InlineData(OrderStatus.Delivered)]
        public void Cancel_ShouldRejectPaidOrderWithoutChangingState(OrderStatus state)
        {
            //Arrange
            var order = AtState(state);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Cancel();

            //Assert
            Assert.Throws<PaidOrderCancellationDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Ship_ShouldUpdateOnlyTargetShipmentAndOrderStatus()
        {
            //Arrange
            var order = PaidMultiSellerOrder();
            var version = order.Version;

            //Acct
            order.Ship(1, "  TRACK-1  ");

            //Assert
            Assert.Equal(OrderStatus.Shipping, order.Status);
            Assert.Equal(ShipmentStatus.Shipped, order.Shipments[0].Status);
            Assert.Equal("TRACK-1", order.Shipments[0].TrackingCode);
            Assert.Equal(ShipmentStatus.Pending, order.Shipments[1].Status);
            Assert.Equal(version + 1, order.Version);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Ship_ShouldRejectInvalidTrackingCode(string? tracking)
        {
            //Arrange
            var order = AtState(OrderStatus.Finally);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Ship(1, tracking!);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Ship_ShouldRejectOverlongTrackingCode()
        {
            //Arrange
            var order = AtState(OrderStatus.Finally);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Ship(1, new string('a', 101));

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Ship_ShouldAcceptMaximumTrackingCodeLength()
        {
            //Arrange
            var order = AtState(OrderStatus.Finally);
            var code = new string('a', 100);

            //Acct
            order.Ship(1, code);

            //Assert
            Assert.Equal(code, Assert.Single(order.Shipments).TrackingCode);
        }

        [Fact]
        public void Ship_ShouldRejectUnknownSeller()
        {
            //Arrange
            var order = AtState(OrderStatus.Finally);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Ship(99, "TRACK");

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Ship_ShouldRejectRepeatedShipment()
        {
            //Arrange
            var order = AtState(OrderStatus.Shipping);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Ship(1, "NEW-TRACK");

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(OrderStatus.Pending)]
        [InlineData(OrderStatus.AwaitingPayment)]
        [InlineData(OrderStatus.Rejected)]
        [InlineData(OrderStatus.Delivered)]
        public void Ship_ShouldRejectOrderInInvalidState(OrderStatus state)
        {
            //Arrange
            var order = AtState(state);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Ship(1, "TRACK");

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Deliver_ShouldCompleteOrderOnlyAfterAllSellerShipmentsAreDelivered()
        {
            //Arrange
            var order = PaidMultiSellerOrder();
            order.Ship(1, "TRACK-1");
            order.Ship(2, "TRACK-2");
            var version = order.Version;

            //Acct
            order.Deliver(1);

            //Assert
            Assert.Equal(OrderStatus.Shipping, order.Status);
            Assert.Equal(ShipmentStatus.Delivered, order.Shipments[0].Status);
            Assert.Equal(ShipmentStatus.Shipped, order.Shipments[1].Status);
            Assert.Equal(version + 1, order.Version);

            //Acct
            order.Deliver(2);

            //Assert
            Assert.Equal(OrderStatus.Delivered, order.Status);
            Assert.All(order.Shipments, x => Assert.Equal(ShipmentStatus.Delivered, x.Status));
            Assert.Equal(version + 2, order.Version);
        }

        [Fact]
        public void Deliver_ShouldRejectUnshippedSellerShipment()
        {
            //Arrange
            var order = PaidMultiSellerOrder();
            order.Ship(1, "TRACK-1");
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Deliver(2);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Deliver_ShouldRejectUnknownSeller()
        {
            //Arrange
            var order = AtState(OrderStatus.Shipping);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Deliver(99);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Fact]
        public void Deliver_ShouldRejectRepeatedDeliveryWhileOtherShipmentsRemain()
        {
            //Arrange
            var order = PaidMultiSellerOrder();
            order.Ship(1, "TRACK-1");
            order.Deliver(1);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Deliver(1);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(OrderStatus.Pending)]
        [InlineData(OrderStatus.AwaitingPayment)]
        [InlineData(OrderStatus.Finally)]
        [InlineData(OrderStatus.Rejected)]
        [InlineData(OrderStatus.Delivered)]
        public void Deliver_ShouldRejectOrderInInvalidState(OrderStatus state)
        {
            //Arrange
            var order = AtState(state);
            var before = Snapshot(order);

            //Acct
            Action action = () => order.Deliver(1);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Collections_ShouldPreventExternalRemoval(bool shipments)
        {
            //Arrange
            var order = AtState(OrderStatus.Finally);
            var before = Snapshot(order);

            //Acct
            Action action = () => ClearCollection(order, shipments);

            //Assert
            Assert.Throws<NotSupportedException>(action);
            Assert.Equal(before, Snapshot(order));
        }

        private static PurchasedBook Book(long sellerId = 1) => new(1, 1, sellerId,
            "Test Book", null, "Publisher", null, "Book Shop", new Slug("test-book"),
            "book.jpg", BookCondition.New, "New book");

        private static OrderAddress Address() => new(new AddressDetails(1, "1234567890",
            "Test Address", "09123456789", "Name", "Family", "1234567891"));

        private static ShippingMethod Shipping() => new("Post", 10m);

        private static Order Cart()
        {
            var order = new OrderBuilder().Build();
            order.AddItem(1, 100m, 2, Book());
            return order;
        }

        private static Order AtState(OrderStatus state)
        {
            var order = Cart();
            if (state == OrderStatus.Pending) return order;
            if (state == OrderStatus.Rejected)
            {
                order.Cancel();
                return order;
            }

            order.Checkout(Address(), Shipping(), Now, Now.AddMinutes(10));
            if (state == OrderStatus.AwaitingPayment) return order;
            order.ConfirmPayment("payment-1", order.TotalPrice, Now);
            if (state == OrderStatus.Finally) return order;
            order.Ship(1, "TRACK-1");
            if (state == OrderStatus.Delivered) order.Deliver(1);
            return order;
        }

        private static Order PaidMultiSellerOrder()
        {
            var order = Cart();
            order.AddItem(2, 50m, 1, Book(2));
            order.Checkout(Address(), Shipping(), Now, Now.AddMinutes(10));
            order.ConfirmPayment("payment-1", order.TotalPrice, Now);
            return order;
        }

        private static void SetId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(entity, id);
        }

        private static void MutateCart(Order order, int operation)
        {
            switch (operation)
            {
                case 0: order.AddItem(2, 100m, 1, Book()); break;
                case 1: order.RemoveItem(0); break;
                case 2: order.ChangeCountItem(0, 3); break;
                case 3: order.IncreaseCountItem(0, 1); break;
                case 4: order.DecreaseCountItem(0, 1); break;
                case 5: order.ApplyDiscount(new Discount("Offer", 1m)); break;
                case 6: order.ApplyDiscount(null); break;
                default: order.Checkout(Address(), Shipping(), Now, Now.AddMinutes(10)); break;
            }
        }

        private static void ClearCollection(Order order, bool shipments)
        {
            if (shipments)
                Assert.IsAssignableFrom<IList<OrderShipment>>(order.Shipments).Clear();
            else
                Assert.IsAssignableFrom<IList<OrderItem>>(order.OrderItems).Clear();
        }

        private static object?[] Snapshot(Order order) => new object?[]
        {
            order.Id, order.UserId, order.CreatedAt, order.UpdatedAt, order.Version, order.Status,
            order.PaymentStatus, order.PaymentReference, order.ReservationExpiresAt,
            order.Address, order.Discount, order.ShippingMethod, order.Subtotal, order.TotalPrice,
            order.ItemCount,
            string.Join(";", order.OrderItems.Select(x =>
                $"{x.Id}:{x.OrderId}:{x.ListingId}:{x.Price}:{x.Count}:{x.Book}")),
            string.Join(";", order.Shipments.Select(x =>
                $"{x.Id}:{x.OrderId}:{x.SellerId}:{x.ShippingCost}:{x.Status}:{x.TrackingCode}"))
        };
    }
}
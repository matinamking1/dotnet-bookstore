using Shop.Domain.Sales.Orders.Policies;
using Common.Domain.Exceptions;
using Test.Domain.Sales.Orders.Builder.Policies;
using Test.Domain.Sales.Orders.Builder.ValueObject;

namespace Test.Domain.Sales.Orders.Policies
{
    public class CheckoutPolicyTests
    {
        [Fact]
        public void Constructor_ShouldPreserveShippingMethodAndReservationDuration()
        {
            //Arrange
            var shipping = new ShippingMethodBuilder().SetShippingType("Express").SetShippingCost(50000m).Build();
            var duration = TimeSpan.FromMinutes(30);
            var builder = new CheckoutPolicyBuilder().SetPerSellerShipping(shipping).SetReservationDuration(duration);

            //Acct
            var policy = builder.Build();

            //Assert
            Assert.Equal(shipping, policy.PerSellerShipping);
            Assert.Equal("Express", policy.PerSellerShipping.ShippingType);
            Assert.Equal(50000m, policy.PerSellerShipping.ShippingCost);
            Assert.Equal(duration, policy.ReservationDuration);
        }

        [Fact]
        public void Constructor_ShouldRejectNullShippingMethod()
        {
            //Arrange
            var builder = new CheckoutPolicyBuilder().SetPerSellerShipping(null!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
        }

        public static TheoryData<TimeSpan> ValidDurations => new()
        {
            TimeSpan.FromTicks(1), TimeSpan.FromMinutes(15),
            TimeSpan.FromDays(1) - TimeSpan.FromTicks(1), TimeSpan.FromDays(1)
        };

        [Theory]
        [MemberData(nameof(ValidDurations))]
        public void Constructor_ShouldAcceptPositiveDurationUpToOneDay(TimeSpan duration)
        {
            //Arrange
            var builder = new CheckoutPolicyBuilder().SetReservationDuration(duration);

            //Acct
            var policy = builder.Build();

            //Assert
            Assert.Equal(duration, policy.ReservationDuration);
        }

        public static TheoryData<TimeSpan> InvalidDurations => new()
        {
            TimeSpan.Zero, TimeSpan.FromTicks(-1), TimeSpan.FromMinutes(-15),
            TimeSpan.FromDays(1) + TimeSpan.FromTicks(1), TimeSpan.FromDays(2),
            TimeSpan.MinValue, TimeSpan.MaxValue
        };

        [Theory]
        [MemberData(nameof(InvalidDurations))]
        public void Constructor_ShouldRejectNonPositiveOrExcessiveDuration(TimeSpan duration)
        {
            //Arrange
            var builder = new CheckoutPolicyBuilder().SetReservationDuration(duration);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldAcceptFreeShippingWithoutChangingShippingValue()
        {
            //Arrange
            var shipping = new ShippingMethodBuilder().SetShippingCost(0m).Build();
            var builder = new CheckoutPolicyBuilder().SetPerSellerShipping(shipping);

            //Acct
            var policy = builder.Build();

            //Assert
            Assert.Equal(0m, policy.PerSellerShipping.ShippingCost);
            Assert.Equal(shipping.ShippingType, policy.PerSellerShipping.ShippingType);
            Assert.Equal(TimeSpan.FromMinutes(15), policy.ReservationDuration);
            Assert.Equal(0m, shipping.ShippingCost);
        }
    }
}
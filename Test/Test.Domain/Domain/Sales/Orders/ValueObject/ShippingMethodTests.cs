using Common.Domain.Exceptions;
using Test.Domain.Domain.Sales.Orders.Builder.ValueObject;

namespace Test.Domain.Domain.Sales.Orders.ValueObject
{
    public class ShippingMethodTests
    {
        [Fact]
        public void Constructor_ShouldPreserveTypeAndCost()
        {
            //Arrange
            var builder = new ShippingMethodBuilder().SetShippingType("Express").SetShippingCost(12345.67m);

            //Acct
            var method = builder.Build();

            //Assert
            Assert.Equal("Express", method.ShippingType);
            Assert.Equal("Express", method.ShipingType);
            Assert.Equal(12345.67m, method.ShippingCost);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingShippingType(string? type)
        {
            //Arrange
            var builder = new ShippingMethodBuilder().SetShippingType(type!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(100)]
        public void Constructor_ShouldAcceptTrimmedTypeLengthBoundaries(int length)
        {
            //Arrange
            var type = new string('a', length);
            var builder = new ShippingMethodBuilder().SetShippingType($"  {type}  ");

            //Acct
            var method = builder.Build();

            //Assert
            Assert.Equal(type, method.ShippingType);
            Assert.Equal(type, method.ShipingType);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongShippingType()
        {
            //Arrange
            var builder = new ShippingMethodBuilder().SetShippingType(new string('a', 101));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        public static TheoryData<decimal> ValidCosts => new()
        {
            0m, 0.01m, 1m, 1.2m, 1.23m, 1.2300m, 9999999999999999.99m
        };

        [Theory]
        [MemberData(nameof(ValidCosts))]
        public void Constructor_ShouldAcceptFreeShippingAndValidPositiveCosts(decimal cost)
        {
            //Arrange
            var builder = new ShippingMethodBuilder().SetShippingCost(cost);

            //Acct
            var method = builder.Build();

            //Assert
            Assert.Equal(cost, method.ShippingCost);
        }

        public static TheoryData<decimal> InvalidCosts => new()
        {
            -0.01m, -100m, 0.001m, 1.234m, 1.235m,
            10000000000000000m, decimal.MinValue, decimal.MaxValue
        };

        [Theory]
        [MemberData(nameof(InvalidCosts))]
        public void Constructor_ShouldRejectInvalidCostWithoutRounding(decimal cost)
        {
            //Arrange
            var builder = new ShippingMethodBuilder().SetShippingCost(cost);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Equality_ShouldCompareNormalizedTypeAndCostByValue()
        {
            //Arrange
            var first = new ShippingMethodBuilder().SetShippingType("  Post  ").SetShippingCost(10.00m).Build();
            var second = new ShippingMethodBuilder().SetShippingType("Post").SetShippingCost(10m).Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.NotSame(first, second);
            Assert.True(equal);
            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        [Theory]
        [InlineData("Express", 10)]
        [InlineData("Post", 11)]
        public void Equality_ShouldDistinguishDifferentTypeOrCost(string type, int cost)
        {
            //Arrange
            var first = new ShippingMethodBuilder().SetShippingType("Post").SetShippingCost(10m).Build();
            var second = new ShippingMethodBuilder().SetShippingType(type).SetShippingCost(cost).Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.False(equal);
            Assert.NotEqual(first, second);
        }
    }
}
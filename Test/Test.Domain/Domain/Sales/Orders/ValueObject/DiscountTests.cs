using Common.Domain.Exceptions;
using Test.Domain.Domain.Sales.Orders.Builder.ValueObject;

namespace Test.Domain.Domain.Sales.Orders.ValueObject
{
    public class DiscountTests
    {
        [Fact]
        public void Constructor_ShouldPreserveValidTitleAndAmount()
        {
            //Arrange
            var builder = new DiscountBuilder().SetDiscountTitle("Book Festival").SetDiscountAmount(12345.67m);

            //Acct
            var discount = builder.Build();

            //Assert
            Assert.Equal("Book Festival", discount.DiscountTitle);
            Assert.Equal(12345.67m, discount.DiscountAmount);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldRejectMissingTitle(string? title)
        {
            //Arrange
            var builder = new DiscountBuilder().SetDiscountTitle(title!);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(100)]
        public void Constructor_ShouldAcceptTitleLengthBoundariesAfterTrimming(int length)
        {
            //Arrange
            var title = new string('a', length);
            var builder = new DiscountBuilder().SetDiscountTitle($"  {title}  ");

            //Acct
            var discount = builder.Build();

            //Assert
            Assert.Equal(title, discount.DiscountTitle);
        }

        [Fact]
        public void Constructor_ShouldRejectTitleLongerThanMaximum()
        {
            //Arrange
            var builder = new DiscountBuilder().SetDiscountTitle(new string('a', 101));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        public static TheoryData<decimal> ValidAmounts => new()
        {
            0.01m, 1m, 1.2m, 1.23m, 1.2300m, 9999999999999999.99m
        };

        [Theory]
        [MemberData(nameof(ValidAmounts))]
        public void Constructor_ShouldAcceptPositiveAmountsWithinPrecisionAndRange(decimal amount)
        {
            //Arrange
            var builder = new DiscountBuilder().SetDiscountAmount(amount);

            //Acct
            var discount = builder.Build();

            //Assert
            Assert.Equal(amount, discount.DiscountAmount);
        }

        public static TheoryData<decimal> InvalidAmounts => new()
        {
            0m, -0.01m, -100m, 0.001m, 1.234m, 1.235m,
            10000000000000000m, decimal.MinValue, decimal.MaxValue
        };

        [Theory]
        [MemberData(nameof(InvalidAmounts))]
        public void Constructor_ShouldRejectInvalidAmountWithoutRounding(decimal amount)
        {
            //Arrange
            var builder = new DiscountBuilder().SetDiscountAmount(amount);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Equality_ShouldUseNormalizedTitleAndAmount()
        {
            //Arrange
            var first = new DiscountBuilder().SetDiscountTitle("  Offer  ").SetDiscountAmount(10.00m).Build();
            var second = new DiscountBuilder().SetDiscountTitle("Offer").SetDiscountAmount(10m).Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.NotSame(first, second);
            Assert.True(equal);
            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        [Theory]
        [InlineData("Different Offer", 10)]
        [InlineData("Offer", 11)]
        public void Equality_ShouldDistinguishDifferentTitlesOrAmounts(string title, int amount)
        {
            //Arrange
            var first = new DiscountBuilder().SetDiscountTitle("Offer").SetDiscountAmount(10m).Build();
            var second = new DiscountBuilder().SetDiscountTitle(title).SetDiscountAmount(amount).Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.False(equal);
            Assert.NotEqual(first, second);
        }
    }
}
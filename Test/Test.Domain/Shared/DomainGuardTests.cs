using Common.Domain.Exceptions;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Shared;

namespace Test.Domain.Shared
{
    public class DomainGuardTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        [InlineData("abcd")]
        public void Text_ShouldRejectMissingOrOverlongValue(string? value)
        {
            //Arrange
            const string name = "Title";

            //Acct
            Action action = () => DomainGuard.Text(value, name, 3);

            //Assert
            var error = Assert.Throws<InvalidDomainException>(action);
            Assert.Contains(name, error.Message);
        }

        [Theory]
        [InlineData(" a ", "a")]
        [InlineData(" abc ", "abc")]
        public void Text_ShouldTrimAndAcceptLengthBoundaries(string value, string expected)
        {
            //Arrange
            const int maximumLength = 3;

            //Acct
            var result = DomainGuard.Text(value, "Title", maximumLength);

            //Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Required_ShouldReturnSameReference()
        {
            //Arrange
            var value = new object();

            //Acct
            var result = DomainGuard.Required(value, "value");

            //Assert
            Assert.Same(value, result);
        }

        [Fact]
        public void Required_ShouldRejectNullAndIdentifyParameter()
        {
            //Arrange
            const string name = "value";

            //Acct
            Action action = () => DomainGuard.Required<object>(null, name);

            //Assert
            var error = Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Contains(name, error.Message);
        }

        [Fact]
        public void Items_ShouldCopyCollectionAndPreserveOrderAndReferences()
        {
            //Arrange
            var first = new object();
            var second = new object();
            var input = new List<object> { first, second };

            //Acct
            var result = DomainGuard.Items(input, "items");
            input.Clear();

            //Assert
            Assert.Equal(2, result.Count);
            Assert.Same(first, result[0]);
            Assert.Same(second, result[1]);
            Assert.NotSame(input, result);
        }

        [Fact]
        public void Items_ShouldAcceptEmptyEnumerable()
        {
            //Arrange
            var input = Enumerable.Empty<object>();

            //Acct
            var result = DomainGuard.Items(input, "items");

            //Assert
            Assert.Empty(result);
        }

        [Fact]
        public void Items_ShouldAcceptLazyEnumerable()
        {
            //Arrange
            var first = new object();
            var second = new object();
            var input = new[] { first, second }.Where(_ => true);

            //Acct
            var result = DomainGuard.Items(input, "items");

            //Assert
            Assert.Equal(new[] { first, second }, result);
        }

        [Fact]
        public void Items_ShouldNotInventDuplicateRule()
        {
            //Arrange
            var value = new object();
            var input = new[] { value, value };

            //Acct
            var result = DomainGuard.Items(input, "items");

            //Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, x => Assert.Same(value, x));
        }

        [Fact]
        public void Items_ShouldRejectNullCollection()
        {
            //Arrange
            const string name = "items";

            //Acct
            Action action = () => DomainGuard.Items<object>(null, name);

            //Assert
            var error = Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Contains(name, error.Message);
        }

        [Fact]
        public void Items_ShouldRejectNullMemberWithoutChangingInput()
        {
            //Arrange
            var input = new List<object> { new object(), null! };

            //Acct
            Action action = () => DomainGuard.Items(input, "items");

            //Assert
            Assert.Throws<NullOrEmptyDomainException>(action);
            Assert.Equal(2, input.Count);
            Assert.Null(input[1]);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(long.MaxValue)]
        public void Id_ShouldReturnPositiveBoundaryValues(long value)
        {
            //Arrange
            const string name = "value";

            //Acct
            var result = DomainGuard.Id(value, name);

            //Assert
            Assert.Equal(value, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(long.MinValue)]
        public void Id_ShouldRejectNonPositiveValues(long value)
        {
            //Arrange
            const string name = "value";

            //Acct
            Action action = () => DomainGuard.Id(value, name);

            //Assert
            var error = Assert.Throws<InvalidDomainException>(action);
            Assert.Contains(name, error.Message);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(int.MaxValue)]
        public void Positive_ShouldReturnPositiveBoundaryValues(int value)
        {
            //Arrange
            const string name = "value";

            //Acct
            var result = DomainGuard.Positive(value, name);

            //Assert
            Assert.Equal(value, result);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void Positive_ShouldRejectNonPositiveValues(int value)
        {
            //Arrange
            const string name = "value";

            //Acct
            Action action = () => DomainGuard.Positive(value, name);

            //Assert
            var error = Assert.Throws<InvalidDomainException>(action);
            Assert.Contains(name, error.Message);
        }

        public static TheoryData<decimal> ValidAmounts => new()
        {
            0.01m, 1m, 1.2m, 1.23m, 1.2300m, 9999999999999999.99m
        };

        public static IEnumerable<object[]> InvalidAmounts() =>
            from value in new[]
            {
                -0.01m, -1m, 0.001m, 1.234m, 1.235m,
                10000000000000000m, decimal.MinValue, decimal.MaxValue
            }
            from allowZero in new[] { false, true }
            select new object[] { value, allowZero };

        [Theory]
        [MemberData(nameof(ValidAmounts))]
        public void Amount_ShouldReturnValidAmountWithoutChangingPrecision(decimal value)
        {
            //Arrange
            const string name = "amount";

            //Acct
            var result = DomainGuard.Amount(value, name);

            //Assert
            Assert.Equal(value, result);
        }

        [Theory]
        [MemberData(nameof(InvalidAmounts))]
        public void Amount_ShouldRejectInvalidAmountRegardlessOfZeroPolicy(decimal value, bool allowZero)
        {
            //Arrange
            const string name = "amount";

            //Acct
            Action action = () => DomainGuard.Amount(value, name, allowZero);

            //Assert
            var error = Assert.Throws<InvalidDomainException>(action);
            Assert.Contains(name, error.Message);
        }

        [Fact]
        public void Amount_ShouldRejectZeroByDefault()
        {
            //Arrange
            const decimal value = 0m;

            //Acct
            Action action = () => DomainGuard.Amount(value, "amount");

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Amount_ShouldAcceptZeroWhenExplicitlyAllowed()
        {
            //Arrange
            const decimal value = 0m;

            //Acct
            var result = DomainGuard.Amount(value, "amount", allowZero: true);

            //Assert
            Assert.Equal(0m, result);
        }

        [Theory]
        [InlineData(BookCondition.New)]
        [InlineData(BookCondition.LikeNew)]
        [InlineData(BookCondition.VeryGood)]
        [InlineData(BookCondition.Good)]
        [InlineData(BookCondition.Acceptable)]
        public void EnumValue_ShouldReturnEveryDefinedValue(BookCondition value)
        {
            //Arrange
            var expected = value;

            //Acct
            var result = DomainGuard.EnumValue(value);

            //Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(5)]
        [InlineData(int.MaxValue)]
        public void EnumValue_ShouldRejectUndefinedValue(int number)
        {
            //Arrange
            var value = (BookCondition)number;

            //Acct
            Action action = () => DomainGuard.EnumValue(value);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("0912345678")]
        [InlineData("091234567890")]
        [InlineData("08123456789")]
        [InlineData("+989123456789")]
        [InlineData("۰۹۱۲۳۴۵۶۷۸۹")]
        [InlineData("09123a56789")]
        [InlineData("09123 56789")]
        public void Phone_ShouldRejectInvalidValue(string? value)
        {
            //Arrange
            var input = value;

            //Acct
            Action action = () => DomainGuard.Phone(input!);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData("09123456789", "09123456789")]
        [InlineData(" 09987654321 ", "09987654321")]
        public void Phone_ShouldReturnValidValue(string value, string expected)
        {
            //Arrange
            var input = value;

            //Acct
            var result = DomainGuard.Phone(input);

            //Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("123456789")]
        [InlineData("12345678901")]
        [InlineData("۱۲۳۴۵۶۷۸۹۰")]
        [InlineData("12345a7890")]
        [InlineData("12345 7890")]
        [InlineData(" 1234567890 ")]
        public void PostalCode_ShouldRejectInvalidValue(string? value)
        {
            //Arrange
            var input = value;

            //Acct
            Action action = () => DomainGuard.PostalCode(input!);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData("0123456789", "0123456789")]
        [InlineData("1234567890", "1234567890")]
        public void PostalCode_ShouldReturnValidValue(string value, string expected)
        {
            //Arrange
            var input = value;

            //Acct
            var result = DomainGuard.PostalCode(input);

            //Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("123456789")]
        [InlineData("12345678901")]
        [InlineData("1234567890")]
        [InlineData("0000000000")]
        [InlineData("1111111111")]
        [InlineData("۱۲۳۴۵۶۷۸۹۱")]
        [InlineData("12345a7891")]
        [InlineData(" 1234567891 ")]
        public void NationalCode_ShouldRejectInvalidValue(string? value)
        {
            //Arrange
            var input = value;

            //Acct
            Action action = () => DomainGuard.NationalCode(input!);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Theory]
        [InlineData("1234567891", "1234567891")]
        [InlineData("9876543210", "9876543210")]
        public void NationalCode_ShouldReturnValidValue(string value, string expected)
        {
            //Arrange
            var input = value;

            //Acct
            var result = DomainGuard.NationalCode(input);

            //Assert
            Assert.Equal(expected, result);
        }
    }
}
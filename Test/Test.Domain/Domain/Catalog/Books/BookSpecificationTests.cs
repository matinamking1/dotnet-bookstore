using Common.Domain.Exceptions;
using FluentAssertions;
using Test.Domain.Domain.Catalog.Books.Builder;

namespace Test.Domain.Domain.Catalog.Books
{
    public class BookSpecificationTests
    {
        [Theory]
        [InlineData("Language", "Persian")]
        [InlineData("زبان", "فارسی")]
        [InlineData("Print Year", "۱۴۰۳")]
        public void Constructor_ShouldCreateSpecification_WhenArgumentsAreValid(string key, string value)
        {
            //Arrange
            var builder = new BookSpecificationBuilder().SetKey(key).SetValue(value);

            //Acct
            var specification = builder.Build();

            //Assert
            specification.Key.Should().Be(key);
            specification.Value.Should().Be(value);
            specification.Id.Should().Be(0);
            specification.BookId.Should().Be(0);
        }

        [Fact]
        public void Constructor_ShouldTrimSurroundingWhitespace_AndPreserveInternalSpacesAndCase()
        {
            //Arrange
            var builder = new BookSpecificationBuilder()
                .SetKey(" \tPrint  Language\r\n ")
                .SetValue(" \tModern  Persian\r\n ");

            //Acct
            var specification = builder.Build();

            //Assert
            specification.Key.Should().Be("Print  Language");
            specification.Value.Should().Be("Modern  Persian");
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(50, 100)]
        [InlineData(50, 1)]
        [InlineData(1, 100)]
        public void Constructor_ShouldAcceptMinimumAndMaximumTrimmedLengths(int keyLength, int valueLength)
        {
            //Arrange
            var key = new string('k', keyLength);
            var value = new string('v', valueLength);
            var builder = new BookSpecificationBuilder().SetKey($"  {key}  ").SetValue($"  {value}  ");

            //Acct
            var specification = builder.Build();

            //Assert
            specification.Key.Should().Be(key);
            specification.Value.Should().Be(value);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldThrow_WhenKeyIsMissing(string? key)
        {
            //Arrange
            // Null is intentional: exercise the runtime domain guard.
            var builder = new BookSpecificationBuilder().SetKey(key!);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_ShouldThrow_WhenValueIsMissing(string? value)
        {
            //Arrange
            // Null is intentional: exercise the runtime domain guard.
            var builder = new BookSpecificationBuilder().SetValue(value!);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [InlineData(51)]
        [InlineData(100)]
        public void Constructor_ShouldThrow_WhenTrimmedKeyExceedsMaximumLength(int length)
        {
            //Arrange
            var builder = new BookSpecificationBuilder().SetKey($"  {new string('k', length)}  ");

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [InlineData(101)]
        [InlineData(200)]
        public void Constructor_ShouldThrow_WhenTrimmedValueExceedsMaximumLength(int length)
        {
            //Arrange
            var builder = new BookSpecificationBuilder().SetValue($"  {new string('v', length)}  ");

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }
    }
}
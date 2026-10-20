using Shop.Domain.Shared.Exceptions;
using Test.Domain.Shared.Builder.ValueObject;

namespace Test.Domain.Shared.ValueObject
{
    public class SlugTests
    {
        [Theory]
        [InlineData("  My Book  ", "my-book")]
        [InlineData("Book/Part\\Chapter", "book-part-chapter")]
        [InlineData("Book.Title!", "book-title")]
        [InlineData("--Book---Title--", "book-title")]
        [InlineData("کتاب\u200cهای خوب", "کتاب-های-خوب")]
        [InlineData("کتاب فارسی ۱۲۳", "کتاب-فارسی-۱۲۳")]
        [InlineData("Cafe\u0301", "café")]
        [InlineData("123", "123")]
        public void Constructor_ShouldNormalizeSupportedText(string value, string expected)
        {
            //Arrange
            var builder = new SlugBuilder().SetValue(value);

            //Acct
            var slug = builder.Build();

            //Assert
            Assert.Equal(expected, slug.Value);
        }

        public static IEnumerable<object?[]> MissingValues() =>
            from value in new[] { null, "", " ", "\t\r\n" }
            from stored in new[] { false, true }
            select new object?[] { value, stored };

        [Theory]
        [MemberData(nameof(MissingValues))]
        public void Creation_ShouldRejectMissingValue(string? value, bool stored)
        {
            //Arrange
            var builder = new SlugBuilder().SetValue(value!);

            //Acct
            Action action = () =>
            {
                if (stored) builder.BuildFromStoredValue();
                else builder.Build();
            };

            //Assert
            Assert.Throws<SlugRequiredDomainException>(action);
        }

        public static IEnumerable<object[]> ControlValues() =>
            from value in new[] { "book\tname", "book\nname", "book\rname", "book\0name", "book\u007fname" }
            from stored in new[] { false, true }
            select new object[] { value, stored };

        [Theory]
        [MemberData(nameof(ControlValues))]
        public void Creation_ShouldRejectControlCharacters(string value, bool stored)
        {
            //Arrange
            var builder = new SlugBuilder().SetValue(value);

            //Acct
            Action action = () =>
            {
                if (stored) builder.BuildFromStoredValue();
                else builder.Build();
            };

            //Assert
            Assert.Throws<InvalidSlugDomainException>(action);
        }

        [Theory]
        [InlineData("!!!")]
        [InlineData("---")]
        [InlineData("/\\")]
        [InlineData("😀")]
        public void Constructor_ShouldRejectValueThatNormalizesToEmpty(string value)
        {
            //Arrange
            var builder = new SlugBuilder().SetValue(value);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidSlugDomainException>(action);
        }

        [Theory]
        [InlineData(1, false)]
        [InlineData(200, false)]
        [InlineData(1, true)]
        [InlineData(200, true)]
        public void Creation_ShouldAcceptLengthBoundaries(int length, bool stored)
        {
            //Arrange
            var value = new string('a', length);
            var builder = new SlugBuilder().SetValue(value);

            //Acct
            var slug = stored ? builder.BuildFromStoredValue() : builder.Build();

            //Assert
            Assert.Equal(value, slug.Value);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Creation_ShouldRejectOverlongValueAndReportMaximumLength(bool stored)
        {
            //Arrange
            var builder = new SlugBuilder().SetValue(new string('a', 201));

            //Acct
            Action action = () =>
            {
                if (stored) builder.BuildFromStoredValue();
                else builder.Build();
            };

            //Assert
            var error = Assert.Throws<SlugTooLongDomainException>(action);
            Assert.Equal(200, error.MaximumLength);
        }

        [Fact]
        public void Constructor_ShouldApplyLengthLimitAfterTrimming()
        {
            //Arrange
            var value = new string('a', 200);
            var builder = new SlugBuilder().SetValue($"  {value}  ");

            //Acct
            var slug = builder.Build();

            //Assert
            Assert.Equal(value, slug.Value);
        }

        [Fact]
        public void FromStoredValue_ShouldIncludeWhitespaceInLengthLimit()
        {
            //Arrange
            var builder = new SlugBuilder().SetValue(" " + new string('a', 200));

            //Acct
            Action action = () => builder.BuildFromStoredValue();

            //Assert
            Assert.Throws<SlugTooLongDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldRejectOverlongInputEvenWhenNormalizationWouldShortenIt()
        {
            //Arrange
            var builder = new SlugBuilder().SetValue("book" + new string('!', 197));

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<SlugTooLongDomainException>(action);
        }

        [Theory]
        [InlineData("Legacy/Book.Title")]
        [InlineData("  Legacy Book  ")]
        [InlineData("Cafe\u0301")]
        [InlineData("!!!")]
        public void FromStoredValue_ShouldPreserveOriginalValueExactly(string value)
        {
            //Arrange
            var builder = new SlugBuilder().SetValue(value);

            //Acct
            var slug = builder.BuildFromStoredValue();

            //Assert
            Assert.Equal(value, slug.Value);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ToString_ShouldReturnValue(bool stored)
        {
            //Arrange
            var builder = new SlugBuilder().SetValue("Legacy/Book.Title");
            var slug = stored ? builder.BuildFromStoredValue() : builder.Build();

            //Acct
            var result = slug.ToString();

            //Assert
            Assert.Equal(slug.Value, result);
        }

        [Fact]
        public void Equality_ShouldCompareNormalizedValuesAcrossIndependentInstances()
        {
            //Arrange
            var first = new SlugBuilder().SetValue("  My Book  ").Build();
            var second = new SlugBuilder().SetValue("my-book").Build();

            //Acct
            var equal = first == second;

            //Assert
            Assert.NotSame(first, second);
            Assert.True(equal);
            Assert.Equal(first, second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        [Fact]
        public void Equality_ShouldCompareStoredAndNormalizedInstancesWithSameValue()
        {
            //Arrange
            var first = new SlugBuilder().SetValue("my-book").Build();
            var second = new SlugBuilder().SetValue("my-book").BuildFromStoredValue();

            //Acct
            var equal = first == second;

            //Assert
            Assert.True(equal);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }

        [Theory]
        [InlineData("other-book")]
        [InlineData("My-Book")]
        public void Equality_ShouldDistinguishDifferentStoredValues(string value)
        {
            //Arrange
            var first = new SlugBuilder().SetValue("my-book").Build();
            var second = new SlugBuilder().SetValue(value).BuildFromStoredValue();

            //Acct
            var equal = first == second;

            //Assert
            Assert.False(equal);
            Assert.NotEqual(first, second);
        }
    }
}
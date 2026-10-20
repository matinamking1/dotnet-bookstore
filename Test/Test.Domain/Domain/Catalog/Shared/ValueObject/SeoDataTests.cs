using Common.Domain.Exceptions;
using FluentAssertions;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Test.Domain.Domain.Catalog.Shared.Builder;

namespace Test.Domain.Domain.Catalog.Shared.ValueObject
{
    public class SeoDataTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Constructor_ShouldSetAllFields_AndTrimSurroundingWhitespace(bool indexPage)
        {
            //Arrange
            var builder = new SeoDataBuilder().SetMetaTitle("  عنوان کتاب  ")
                .SetMetaDescription("  Book  description  ").SetMetaKeyWords("  Books, Literature  ")
                .SetIndexPage(indexPage).SetCanonical("  /catalog/Book  ").SetSchema("  { \"name\": \"Book\" }  ");

            //Acct
            var seo = builder.Build();

            //Assert
            seo.MetaTitle.Should().Be("عنوان کتاب");
            seo.MetaDescription.Should().Be("Book  description");
            seo.MetaKeyWords.Should().Be("Books, Literature");
            seo.IndexPage.Should().Be(indexPage);
            seo.Canonical.Should().Be("/catalog/Book");
            seo.Schema.Should().Be("{ \"name\": \"Book\" }");
        }

        public static IEnumerable<object[]> TextFields()
        {
            yield return new object[] { "MetaTitle", 500 };
            yield return new object[] { "MetaDescription", 500 };
            yield return new object[] { "MetaKeyWords", 500 };
            yield return new object[] { "Canonical", 2000 };
            yield return new object[] { "Schema", 20000 };
        }

        public static IEnumerable<object?[]> InvalidTexts()
        {
            foreach (var field in TextFields())
            foreach (var value in new[] { null, "", "   ", "\t\r\n", new string('x', (int)field[1] + 1) })
                yield return new object?[] { field[0], value };
        }

        [Theory]
        [MemberData(nameof(InvalidTexts))]
        public void Constructor_ShouldRejectMissingOrTooLongText(string field, string? value)
        {
            //Arrange
            // Null deliberately exercises runtime guards of the domain constructor.
            var builder = SetField(new SeoDataBuilder(), field, value!);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [MemberData(nameof(TextFields))]
        public void Constructor_ShouldAcceptMaximumLengthAfterTrimming(string field, int maximumLength)
        {
            //Arrange
            var value = new string('x', maximumLength);
            var builder = SetField(new SeoDataBuilder(), field, $"  {value}  ");

            //Acct
            var seo = builder.Build();

            //Assert
            ReadField(seo, field).Should().Be(value);
        }

        [Theory]
        [MemberData(nameof(TextFields))]
        public void Constructor_ShouldAcceptSingleCharacter(string field, int maximumLength)
        {
            //Arrange
            var builder = SetField(new SeoDataBuilder(), field, "x");

            //Acct
            var seo = builder.Build();

            //Assert
            ReadField(seo, field).Should().Be("x");
            ReadField(seo, field).Length.Should().BeLessThanOrEqualTo(maximumLength);
        }

        [Fact]
        public void CreateEmpty_ShouldReturnEmptyMetadata_WithIndexingDisabled()
        {
            //Arrange

            //Acct
            var seo = SeoData.CreateEmpty();

            //Assert
            seo.MetaTitle.Should().BeEmpty();
            seo.MetaDescription.Should().BeEmpty();
            seo.MetaKeyWords.Should().BeEmpty();
            seo.Canonical.Should().BeEmpty();
            seo.Schema.Should().BeEmpty();
            seo.IndexPage.Should().BeFalse();
        }

        [Fact]
        public void CreateEmpty_ShouldReturnDistinctButValueEqualInstances()
        {
            //Arrange
            var first = SeoData.CreateEmpty();

            //Acct
            var second = SeoData.CreateEmpty();

            //Assert
            second.Should().NotBeSameAs(first);
            second.Should().Be(first);
            second.GetHashCode().Should().Be(first.GetHashCode());
        }

        [Theory]
        [InlineData(1)]
        [InlineData(500)]
        public void EnsureValidForCategory_ShouldAcceptAllowedCanonical_WithoutChangingMetadata(int length)
        {
            //Arrange
            var seo = new SeoDataBuilder().SetCanonical(new string('c', length)).Build();
            var before = seo with { };

            //Acct
            Action act = () => seo.EnsureValidForCategory();

            //Assert
            act.Should().NotThrow();
            seo.Should().Be(before);
        }

        [Theory]
        [InlineData(501)]
        [InlineData(2000)]
        public void EnsureValidForCategory_ShouldRejectLongCanonical_WithoutChangingMetadata(int length)
        {
            //Arrange
            // A valid catalog value may exceed the category-specific limit.
            var seo = new SeoDataBuilder().SetCanonical(new string('c', length)).Build();
            var before = seo with { };

            //Acct
            Action act = () => seo.EnsureValidForCategory();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            seo.Should().Be(before);
        }

        [Fact]
        public void EnsureValidForCategory_ShouldRejectEmptyMetadata()
        {
            //Arrange
            var seo = SeoData.CreateEmpty();
            var before = seo with { };

            //Acct
            Action act = () => seo.EnsureValidForCategory();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            seo.Should().Be(before);
        }

        [Fact]
        public void Equality_ShouldCompareValues_AndGiveEqualHashesForEqualMetadata()
        {
            //Arrange
            var first = new SeoDataBuilder().Build();
            var second = new SeoDataBuilder().SetMetaTitle("  Test title  ").Build();

            //Acct
            var equal = first == second;
            var values = new HashSet<SeoData> { first, second };

            //Assert
            equal.Should().BeTrue();
            first.Equals(second).Should().BeTrue();
            second.Should().NotBeSameAs(first);
            second.GetHashCode().Should().Be(first.GetHashCode());
            values.Should().ContainSingle();
        }

        [Theory]
        [InlineData("MetaTitle")]
        [InlineData("MetaDescription")]
        [InlineData("MetaKeyWords")]
        [InlineData("Canonical")]
        [InlineData("Schema")]
        [InlineData("IndexPage")]
        public void Equality_ShouldIncludeEveryField(string field)
        {
            //Arrange
            var original = new SeoDataBuilder().Build();
            var builder = new SeoDataBuilder();
            if (field == "IndexPage") builder.SetIndexPage(false);
            else SetField(builder, field, "Different value");
            var changed = builder.Build();

            //Acct
            var equal = original == changed;

            //Assert
            equal.Should().BeFalse();
            original.Equals(changed).Should().BeFalse();
        }

        [Fact]
        public void Equality_ShouldRejectNull()
        {
            //Arrange
            var seo = new SeoDataBuilder().Build();
            SeoData? absent = null;

            //Acct
            var equal = seo == absent;

            //Assert
            equal.Should().BeFalse();
            seo.Equals(absent).Should().BeFalse();
        }

        [Fact]
        public void Properties_ShouldNotExposePublicSetters()
        {
            //Arrange
            var properties = typeof(SeoData).GetProperties();

            //Acct
            var publicSetters = properties.Where(property => property.GetSetMethod() != null).ToArray();

            //Assert
            publicSetters.Should().BeEmpty();
        }

        private static SeoDataBuilder SetField(SeoDataBuilder builder, string field, string value) => field switch
        {
            "MetaTitle" => builder.SetMetaTitle(value),
            "MetaDescription" => builder.SetMetaDescription(value),
            "MetaKeyWords" => builder.SetMetaKeyWords(value),
            "Canonical" => builder.SetCanonical(value),
            "Schema" => builder.SetSchema(value),
            _ => throw new ArgumentOutOfRangeException(nameof(field))
        };

        private static string ReadField(SeoData seo, string field) => field switch
        {
            "MetaTitle" => seo.MetaTitle,
            "MetaDescription" => seo.MetaDescription,
            "MetaKeyWords" => seo.MetaKeyWords,
            "Canonical" => seo.Canonical,
            "Schema" => seo.Schema,
            _ => throw new ArgumentOutOfRangeException(nameof(field))
        };
    }
}
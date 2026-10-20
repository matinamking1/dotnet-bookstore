using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Shared.Exceptions;
using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Domain.Shared
{
    public class SlugTests
    {
        [Theory]
        [InlineData(" Book Title! ", "book-title")]
        [InlineData("کتاب فارسی", "کتاب-فارسی")]
        [InlineData("A/B+C.D", "abcd")]
        [InlineData("  Book--Title  ", "book--title")]
        public void New_values_preserve_existing_normalization_rules(string input, string expected)
        {
            var slug = new Slug(input);
            Assert.Equal(expected, slug.Value);
            Assert.Equal(expected, slug.ToString());
            Assert.Equal(slug, new Slug(expected));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Missing_slug_has_a_specific_domain_error(string? value) =>
            Assert.Throws<SlugRequiredDomainException>(() => new Slug(value));

        [Theory]
        [InlineData("!!!")]
        [InlineData(" /.+ ")]
        [InlineData("book\nname")]
        [InlineData("book\tname")]
        [InlineData("book\0name")]
        public void Unusable_values_have_a_specific_domain_error(string value) =>
            Assert.Throws<InvalidSlugDomainException>(() => new Slug(value));

        [Fact]
        public void Length_limit_is_checked_without_truncation()
        {
            Assert.Equal(new string('s', 200), new Slug($" {new string('s', 200)} ").Value);
            var error = Assert.Throws<SlugTooLongDomainException>(() => new Slug(new string('s', 201)));
            Assert.Equal(200, error.MaximumLength);
            Assert.Throws<SlugTooLongDomainException>(() => new Slug(new string('!', 201)));
        }

        [Fact]
        public void Equal_values_have_equal_hashes_and_no_public_mutator()
        {
            var first = new Slug("Book");
            var second = new Slug("book");
            Assert.NotSame(first, second);
            Assert.True(first == second);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
            Assert.NotEqual(first, new Slug("other"));
            Assert.Null(typeof(Slug).GetProperty(nameof(Slug.Value))!.SetMethod);
        }

        [Fact]
        public void Rehydration_preserves_stored_urls_without_rewriting_history()
        {
            var stored = "Legacy/Book.Title";
            Assert.Equal(stored, Slug.FromStoredValue(stored).Value);
            Assert.NotEqual(Slug.FromStoredValue(stored), new Slug(stored));
            Assert.Throws<SlugRequiredDomainException>(() => Slug.FromStoredValue(" "));
            Assert.Throws<SlugTooLongDomainException>(() => Slug.FromStoredValue(new string('s', 201)));
            Assert.Throws<SlugTooLongDomainException>(() => Slug.FromStoredValue($" {new string('s', 200)} "));
        }

        [Fact]
        public void Invalid_slug_construction_prevents_aggregate_edits()
        {
            var books = Substitute.For<IBookDomainService>();
            books.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            var book = new Book(books, "Original", "cover.jpg", "Description", 1, 2, 3, new Slug("original"), SeoData.CreateEmpty());
            Assert.Throws<InvalidSlugDomainException>(() => book.Edit(books, "Changed", "Changed", 1, 2, 3, new Slug("!!!"), SeoData.CreateEmpty()));
            Assert.Equal("Original", book.Title);
            Assert.Equal(new Slug("original"), book.Slug);

            var authors = Substitute.For<IAuthorDomainService>();
            var author = new Author(authors, "Original", new Slug("original"), "Biography");
            Assert.Throws<SlugRequiredDomainException>(() => author.Edit(authors, "Changed", new Slug(""), "Changed"));
            Assert.Equal("Original", author.Name);
            Assert.Equal("Biography", author.Biography);
            Assert.Equal(0, author.Version);

            var categories = Substitute.For<ICategoryDomainService>();
            var seo = new SeoData("Title", "Description", "Keywords", true, "https://example.test", "{}");
            var category = new Category("Original", new Slug("original"), seo, categories);
            Assert.Throws<SlugTooLongDomainException>(() => category.Edit("Changed", new Slug(new string('s', 201)), seo, categories));
            Assert.Equal("Original", category.Title);
            Assert.Equal(new Slug("original"), category.Slug);
        }

        [Fact]
        public void Uniqueness_remains_a_scoped_domain_service_rule()
        {
            var books = Substitute.For<IBookDomainService>();
            books.SlugIsExist(new Slug("taken")).Returns(true);
            Assert.Throws<SlugIsDuplicateDomainException>(() => new Book(books, "Book", "cover.jpg", "Description", 1, 2, 3, new Slug("Taken"), SeoData.CreateEmpty()));
            var authors = Substitute.For<IAuthorDomainService>();
            authors.SlugIsInUse(new Slug("taken"), 0).Returns(true);
            Assert.Throws<SlugIsDuplicateDomainException>(() => new Author(authors, "Author", new Slug("Taken")));
            var categories = Substitute.For<ICategoryDomainService>();
            categories.SlugIsExist(new Slug("taken")).Returns(true);
            Assert.Throws<SlugIsDuplicateDomainException>(() => new Category("Category", new Slug("Taken"), SeoData.CreateEmpty(), categories));
        }
    }
}

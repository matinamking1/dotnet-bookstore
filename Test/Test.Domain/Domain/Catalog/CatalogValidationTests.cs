using Shop.Domain.Shared.ValueObject;
using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Catalog.Shared;

namespace Test.Domain.Domain.Catalog
{
    public class CatalogValidationTests
    {
        private static Book Book()
        {
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            return new Book(service, "Book", "cover.jpg", "Description", 1, 2, 3, new Slug("book"), SeoData.CreateEmpty());
        }

        [Theory]
        [InlineData(0, 501)]
        [InlineData(1, 501)]
        [InlineData(2, 501)]
        [InlineData(3, 2001)]
        [InlineData(4, 20001)]
        public void Seo_rejects_values_that_cannot_be_persisted(int field, int length)
        {
            var values = new[] { "", "", "", "", "" };
            values[field] = new string('x', length);
            Assert.Throws<InvalidDomainException>(() => new SeoData(values[0], values[1], values[2], true, values[3], values[4]));
        }

        [Fact]
        public void Seo_accepts_exact_limits_and_empty_values_but_rejects_null()
        {
            var seo = new SeoData(new string('x', 500), new string('x', 500), new string('x', 500),
                true, new string('x', 2000), new string('x', 20000));
            Assert.Equal(2000, seo.Canonical.Length);
            Assert.Equal(string.Empty, SeoData.CreateEmpty().Canonical);
            Assert.Throws<InvalidDomainException>(() => new SeoData(null!, "", "", false, "", ""));
        }

        [Fact]
        public void Category_rejects_long_canonical_without_mutating_existing_state()
        {
            var service = Substitute.For<ICategoryDomainService>();
            var category = new Category("Original", new Slug("original"), SeoData.CreateEmpty(), service);
            var seo = new SeoData("", "", "", true, new string('x', 501), "");
            Assert.Throws<InvalidDomainException>(() => category.Edit("Changed", new Slug("changed"), seo, service));
            Assert.Equal("Original", category.Title);
            Assert.Equal("original", category.Slug.Value);
            Assert.Throws<InvalidDomainException>(() => category.AddChild("Child", new Slug("child"), seo, service));
            Assert.Empty(category.Children);
            category.Edit("Original", new Slug("original"), new SeoData("", "", "", true, new string('x', 500), ""), service);
        }

        [Fact]
        public void Book_retains_its_larger_canonical_limit()
        {
            var book = Book();
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            book.Edit(service, "Book", "Description", 1, 2, 3, new Slug("book"),
                new SeoData("", "", "", true, new string('x', 2000), ""));
            Assert.Equal(2000, book.SeoData.Canonical.Length);
        }

        [Fact]
        public void Invalid_owned_inputs_leave_book_collections_unchanged()
        {
            var book = Book();
            book.SetAuthors(new[] { 1L });
            book.AddImage(new BookImage("photo.jpg", 0));
            book.SetSpecification(new List<BookSpecification> { new("Size", "Small") });
            Assert.Throws<NullOrEmptyDomainException>(() => book.AddImage(null!));
            Assert.Throws<NullOrEmptyDomainException>(() => book.SetAuthors(null!));
            Assert.Throws<InvalidDomainException>(() => book.SetAuthors(new[] { 1L, 0L }));
            Assert.Throws<NullOrEmptyDomainException>(() => book.SetSpecification(null!));
            Assert.Throws<NullOrEmptyDomainException>(() => book.SetSpecification(new List<BookSpecification> { null! }));
            Assert.Equal(1L, Assert.Single(book.Authors).AuthorId);
            Assert.Equal("photo.jpg", Assert.Single(book.Images).ImageName);
            Assert.Equal("Size", Assert.Single(book.Specifications).Key);
        }
    }
}

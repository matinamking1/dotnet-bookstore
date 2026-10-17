using Shop.Domain.Shared.Exceptions;
using Shop.Domain.Shared.ValueObject;
using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared;

namespace Test.Domain.Domain.Catalog
{
    public class AuthorTests
    {
        [Fact]
        public void Same_name_does_not_merge_independent_authors()
        {
            var service = Substitute.For<IAuthorDomainService>();
            var first = new Author(service, " Author ", new Slug("first-author"));
            var second = new Author(service, "Author", new Slug("second-author"), "Biography");
            Assert.NotEqual(first, second);
            Assert.Equal("Author", first.Name);
            Assert.Null(first.Biography);
            Assert.Equal("Biography", second.Biography);
        }

        [Fact]
        public void Failed_edit_preserves_profile_and_version()
        {
            var service = Substitute.For<IAuthorDomainService>();
            var author = new Author(service, "Author", new Slug("author"), "Biography");
            service.SlugIsInUse(new Slug("taken"), 0).Returns(true);
            Assert.Throws<SlugIsDuplicateDomainException>(() => author.Edit(service, "Changed", new Slug("taken"), "Changed"));
            Assert.Equal("Author", author.Name);
            Assert.Equal("author", author.Slug.Value);
            Assert.Equal("Biography", author.Biography);
            Assert.Equal(0, author.Version);
            author.Edit(service, "Updated", new Slug("updated"), null);
            Assert.Equal(1, author.Version);
            Assert.Null(author.Biography);
        }

        [Theory]
        [InlineData(null, "slug")]
        [InlineData("", "slug")]
        [InlineData("   ", "slug")]
        public void Invalid_profile_is_rejected(string? name, string slug)
        {
            Assert.Throws<InvalidDomainException>(() => new Author(Substitute.For<IAuthorDomainService>(), name!, new Slug(slug)));
        }

        [Fact]
        public void Profile_length_limits_are_enforced()
        {
            var service = Substitute.For<IAuthorDomainService>();
            Assert.Throws<InvalidDomainException>(() => new Author(service, new string('n', 201), new Slug("slug")));
            Assert.Throws<SlugTooLongDomainException>(() => new Author(service, "Name", new Slug(new string('s', 201))));
            Assert.Throws<InvalidDomainException>(() => new Author(service, "Name", new Slug("slug"), new string('b', 20001)));
            Assert.Throws<InvalidDomainException>(() => new Author(service, "Name", new Slug("slug"), "   "));
            var author = new Author(service, new string('n', 200), new Slug(new string('s', 200)), new string('b', 20000));
            Assert.Equal(20000, author.Biography!.Length);
        }

        [Fact]
        public void Book_links_are_changed_only_by_book_and_invalid_replacement_is_atomic()
        {
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            var book = new Book(service, "Book", "cover.jpg", "Description", 1, 2, 3, new Slug("book"), SeoData.CreateEmpty());
            var ids = new List<long> { 10, 20 };
            book.SetAuthors(ids);
            ids.Clear();
            Assert.Equal(new long[] { 10, 20 }, book.Authors.Select(x => x.AuthorId));
            Assert.Throws<InvalidDomainException>(() => book.SetAuthors(new long[] { 10, 10 }));
            Assert.Throws<InvalidDomainException>(() => book.SetAuthors(new long[] { 0 }));
            Assert.Throws<InvalidDomainException>(() => book.SetAuthors(Array.Empty<long>()));
            Assert.Throws<NullOrEmptyDomainException>(() => book.SetAuthors(null!));
            Assert.Equal(new long[] { 10, 20 }, book.Authors.Select(x => x.AuthorId));
            book.SetAuthors(new long[] { 20, 30 });
            Assert.Equal(new long[] { 20, 30 }, book.Authors.Select(x => x.AuthorId));
        }
    }
}

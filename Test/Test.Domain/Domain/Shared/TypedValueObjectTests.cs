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
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Shared;
using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Domain.Shared
{
    public class TypedValueObjectTests
    {
        private static SeoData Seo() => new("Title", "Description", "Keywords", true, "https://example.test", "{}");
        private static IBookDomainService BookService()
        {
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            return service;
        }

        [Fact]
        public void Validated_slug_is_passed_directly_and_snapshot_is_not_normalized_again()
        {
            var slug = new Slug(" Book Title! ");
            var book = new Book(BookService(), "Book", "cover.jpg", "Description", 1, 2, 3, slug, Seo());
            var author = new Author(Substitute.For<IAuthorDomainService>(), "Author", slug);
            var category = new Category("Category", slug, Seo(), Substitute.For<ICategoryDomainService>());
            Assert.Same(slug, book.Slug);
            Assert.Same(slug, author.Slug);
            Assert.Same(slug, category.Slug);

            var historical = Slug.FromStoredValue("Legacy/Book.Title");
            var snapshot = new PurchasedBook(1, 2, 3, "Book", null, "Publisher", null, "Shop", historical,
                "cover.jpg", BookCondition.New, "New");
            Assert.Same(historical, snapshot.Slug);
            Assert.Equal("Legacy/Book.Title", snapshot.Slug.Value);
        }

        [Fact]
        public void Null_slug_is_rejected_before_editing_aggregate_state()
        {
            var books = BookService();
            var original = new Slug("original");
            var book = new Book(books, "Original", "cover.jpg", "Description", 1, 2, 3, original, Seo());
            Assert.Throws<NullOrEmptyDomainException>(() => book.Edit(books, "Changed", "Changed", 1, 2, 3, null!, Seo()));
            Assert.Equal("Original", book.Title);
            Assert.Same(original, book.Slug);

            var authors = Substitute.For<IAuthorDomainService>();
            var author = new Author(authors, "Original", original, "Biography");
            Assert.Throws<NullOrEmptyDomainException>(() => author.Edit(authors, "Changed", null!, "Changed"));
            Assert.Equal("Original", author.Name);
            Assert.Equal(0, author.Version);
            Assert.Same(original, author.Slug);

            var categories = Substitute.For<ICategoryDomainService>();
            var category = new Category("Original", original, Seo(), categories);
            Assert.Throws<NullOrEmptyDomainException>(() => category.Edit("Changed", null!, Seo(), categories));
            Assert.Equal("Original", category.Title);
            Assert.Same(original, category.Slug);
            Assert.Throws<NullOrEmptyDomainException>(() => new PurchasedBook(1, 2, 3, "Book", null, "Publisher", null,
                "Shop", null!, "cover.jpg", BookCondition.New, "New"));
        }

        [Fact]
        public void Shared_address_value_creates_independent_user_entities_and_edits_only_the_owner()
        {
            var service = Substitute.For<IUserDomainService>();
            var first = User.Register("first@example.com", "hash", service);
            var second = User.Register("second@example.com", "hash", service);
            var details = new AddressDetails(1, "1234567890", "Original", "09123456789", "Name", "Family", "1234567891");
            first.AddAddress(details);
            second.AddAddress(details);
            Assert.NotSame(Assert.Single(first.Addresses), Assert.Single(second.Addresses));
            var changed = new AddressDetails(1, "1234567890", "Changed", "09123456789", "Name", "Family", "1234567891");
            first.EditAddress(changed, first.Addresses[0].Id);
            Assert.Equal("Changed", first.Addresses[0].PostalAddress);
            Assert.Equal("Original", second.Addresses[0].PostalAddress);
            Assert.Equal("Original", details.PostalAddress);
            Assert.Equal(2, first.Version);
            Assert.Equal(1, second.Version);
        }

        [Fact]
        public void Order_address_accepts_validated_details_and_rejects_null()
        {
            var details = new AddressDetails(1, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891");
            var address = new OrderAddress(details);
            Assert.Equal(details.CityId, address.CityId);
            Assert.Equal(details.PostalCode, address.PostalCode);
            Assert.Equal(details.PostalAddress, address.PostalAddress);
            Assert.Equal(details.PhoneNumber, address.PhoneNumber);
            Assert.Equal(details.Name, address.Name);
            Assert.Equal(details.Family, address.Family);
            Assert.Equal(details.NationalCode, address.NationalCode);
            Assert.Throws<NullOrEmptyDomainException>(() => new OrderAddress(null!));
        }

        [Fact]
        public void Checkout_copies_the_owned_address_without_changing_its_value()
        {
            var details = new AddressDetails(1, "1234567890", "Address", "09123456789", "Name", "Family", "1234567891");
            var address = new OrderAddress(details);
            var order = new Order(1);
            order.AddItem(1, 100m, 1, new PurchasedBook(1, 2, 3, "Book", null, "Publisher", null, "Shop",
                new Slug("book"), "cover.jpg", BookCondition.New, "New"));
            var now = new DateTime(2026, 10, 17, 12, 0, 0, DateTimeKind.Utc);
            order.Checkout(address, new ShippingMethod("Post", 10), now, now.AddMinutes(15));
            Assert.NotSame(address, order.Address);
            Assert.Equal(address, order.Address);
        }
    }
}

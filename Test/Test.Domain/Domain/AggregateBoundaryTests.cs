using Shop.Domain.Shared.ValueObject;
using Common.Domain;
using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Shared;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Test.Domain.Domain
{
    public class AggregateBoundaryTests
    {
        [Fact]
        public void Shared_seedwork_events_are_read_only_and_can_be_cleared()
        {
            var root = new Wishlist(1);
            var notification = new TestEvent();
            root.AddDomainEvent(notification);
            Assert.Throws<NotSupportedException>(() => ((IList<BaseDomainEvent>)root.DomainEvents).Clear());
            root.ClearDomainEvents();
            Assert.Empty(root.DomainEvents);
        }

        [Fact]
        public void Wishlist_matches_edition_price_and_acceptable_condition_without_duplicates()
        {
            //Arrange
            var wishlist = new Wishlist(1);

            //Acct
            var item = wishlist.Add(1, 2, 1000, BookCondition.Good);

            //Assert
            Assert.Same(item, Assert.Single(wishlist.Items));
            Assert.True(item.Matches(1, 2, 900, BookCondition.LikeNew));
            Assert.False(item.Matches(1, 3, 900, BookCondition.LikeNew));
            Assert.False(item.Matches(1, 2, 1001, BookCondition.New));
            Assert.False(item.Matches(1, 2, 900, BookCondition.Acceptable));
            Assert.Throws<InvalidDomainException>(() => wishlist.Add(1, 2, null, null));

            //Arrange
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(item, 1L);

            //Acct
            wishlist.Remove(item.Id);

            //Assert
            Assert.Empty(wishlist.Items);
        }

        [Fact]
        public void Roles_reject_duplicate_permissions_in_bulk_and_duplicate_renamed_titles()
        {
            var service = Substitute.For<IRoleDomainService>();
            var role = new Role("Role", service);
            Assert.Throws<InvalidDomainException>(() => role.AddPermissions(new()
            {
                new(Permission.ManageCatalog), new(Permission.ManageCatalog)
            }));
            Assert.Empty(role.RolePermissions);
            service.TitleIsExist("Taken").Returns(true);
            Assert.Throws<InvalidDomainException>(() => role.Edit("Taken", service));
            Assert.Equal("Role", role.Title);
        }

        [Fact]
        public void Books_do_not_share_owned_entity_instances_between_aggregates()
        {
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            var first = new Book(service, "First", "cover.jpg", "Description", 1, 2, 3, new Slug("first"), SeoData.CreateEmpty());
            var second = new Book(service, "Second", "cover.jpg", "Description", 1, 2, 3, new Slug("second"),
                SeoData.CreateEmpty());
            var image = new BookImage("image.jpg", 1);
            first.AddImage(image);
            second.AddImage(image);
            Assert.NotSame(first.Images[0], second.Images[0]);
            var specifications = new List<BookSpecification> { new("Key", "Value") };
            first.SetSpecification(specifications);
            second.SetSpecification(specifications);
            Assert.NotSame(first.Specifications[0], second.Specifications[0]);
        }

        [Theory]
        [InlineData("0912345678", "1234567890")]
        [InlineData("08123456789", "1234567890")]
        [InlineData("09123456789", "12345")]
        public void Address_details_validate_phone_and_postal_code_in_domain(string phone, string postal)
        {
            Assert.Throws<InvalidDomainException>(() => new AddressDetails(1, postal, "Address", phone,
                "Name", "Family", "1234567891"));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(0.001)]
        public void Money_rejects_negative_zero_and_unpersistable_fractional_values(double amount) =>
            Assert.Throws<InvalidDomainException>(() => DomainGuard.Amount((decimal)amount, "Price"));

        private class TestEvent : BaseDomainEvent
        {
        }
    }
}
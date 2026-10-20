using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Customers.Wishlists;

namespace Test.Domain.Domain.Customers.Wishlists
{
    public class WishlistIdentityTests
    {
        [Fact]
        public void Add_ShouldReturnBaseEntityChild_WhoseIdentityIsAssignedByPersistence()
        {
            //Arrange
            var wishlist = new Wishlist(1);

            //Acct
            var item = wishlist.Add(10, null, 100m, null);

            //Assert
            Assert.IsAssignableFrom<BaseEntity>(item);
            Assert.Equal(0L, item.Id);
            Assert.NotEqual(default, item.CreatedAt);
            Assert.Same(item, Assert.Single(wishlist.Items));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(999)]
        public void Remove_ShouldRejectInvalidOrUnknownIdentity_WithoutRemovingUnsavedChildren(long id)
        {
            //Arrange
            var wishlist = new Wishlist(1);
            var item = wishlist.Add(10, null, null, null);
            var version = wishlist.Version;

            //Acct
            Action act = () => wishlist.Remove(id);

            //Assert
            Assert.Throws<InvalidDomainException>(act);
            Assert.Same(item, Assert.Single(wishlist.Items));
            Assert.Equal(version, wishlist.Version);
        }

        [Fact]
        public void Remove_ShouldUseLongIdentity_AndKeepOtherChildren()
        {
            //Arrange
            var wishlist = new Wishlist(1);
            var first = wishlist.Add(10, null, null, null);
            var second = wishlist.Add(20, null, null, null);
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(first, 101L);
            property.SetValue(second, 102L);
            var version = wishlist.Version;

            //Acct
            wishlist.Remove(101L);

            //Assert
            Assert.Same(second, Assert.Single(wishlist.Items));
            Assert.Equal(version + 1, wishlist.Version);
        }
    }
}

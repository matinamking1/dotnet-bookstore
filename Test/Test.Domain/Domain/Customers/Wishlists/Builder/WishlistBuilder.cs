using Shop.Domain.Customers.Wishlists;

namespace Test.Domain.Domain.Customers.Wishlists.Builder
{
    internal sealed class WishlistBuilder
    {
        private long _userId = 1;

        public WishlistBuilder SetUserId(long userId)
        {
            _userId = userId;
            return this;
        }

        public Wishlist Build()
        {
            return new Wishlist(_userId);
        }
    }
}
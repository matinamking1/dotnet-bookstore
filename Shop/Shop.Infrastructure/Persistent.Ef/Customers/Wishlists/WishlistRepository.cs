using Microsoft.EntityFrameworkCore;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Customers.Wishlists.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;

namespace Shop.Infrastructure.Persistent.Ef.Customers.Wishlists
{
    internal class WishlistRepository : BaseRepository<Wishlist>, IWishlistRepository
    {
        public WishlistRepository(ShopContext context) : base(context) { }
        public Task<Wishlist?> GetByUser(long userId, CancellationToken cancellationToken = default) =>
            Context.Wishlists.AsTracking().FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }
}

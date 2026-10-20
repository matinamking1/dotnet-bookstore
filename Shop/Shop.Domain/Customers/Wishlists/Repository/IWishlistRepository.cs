using Common.Domain.Repository;

namespace Shop.Domain.Customers.Wishlists.Repository
{
    public interface IWishlistRepository : IBaseRepository<Wishlist>
    {
        Task<Wishlist?> GetByUser(long userId, CancellationToken cancellationToken = default);
    }
}
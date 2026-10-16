using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;
namespace Shop.Infrastructure.Persistent.Ef.Marketplace.Sellers
{
    internal class SellerRepository : BaseRepository<Seller>, ISellerRepository
    {
        public SellerRepository(ShopContext context) : base(context) { }
    }
}

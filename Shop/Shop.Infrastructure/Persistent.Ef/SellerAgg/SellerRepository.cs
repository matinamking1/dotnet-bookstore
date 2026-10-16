using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Infrastructure._Utilities;
namespace Shop.Infrastructure.Persistent.Ef.SellerAgg
{
    internal class SellerRepository : BaseRepository<Seller>, ISellerRepository
    {
        public SellerRepository(ShopContext context) : base(context) { }
    }
}

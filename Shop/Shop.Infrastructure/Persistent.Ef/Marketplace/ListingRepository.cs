using Shop.Domain.Marketplace.Listings;
using Shop.Infrastructure._Utilities;
namespace Shop.Infrastructure.Persistent.Ef.Marketplace
{
    internal class ListingRepository : BaseRepository<Listing>, IListingRepository
    {
        public ListingRepository(ShopContext context) : base(context) { }
    }
}

using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;
namespace Shop.Infrastructure.Persistent.Ef.Marketplace.Listings
{
    internal class ListingRepository : BaseRepository<Listing>, IListingRepository
    {
        public ListingRepository(ShopContext context) : base(context) { }
    }
}

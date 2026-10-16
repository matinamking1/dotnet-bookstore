using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;

namespace Shop.Infrastructure.Persistent.Ef.Geography.Cities
{
    public class CityRepository : BaseRepository<City>, ICityRepository
    {
        public CityRepository(ShopContext context) : base(context)
        {
        }
    }
}
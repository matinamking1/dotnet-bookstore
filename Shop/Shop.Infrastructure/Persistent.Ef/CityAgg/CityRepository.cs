using Shop.Domain.Geography.Cities;
using Shop.Domain.Geography.Cities.Repository;
using Shop.Infrastructure._Utilities;

namespace Shop.Infrastructure.Persistent.Ef.CityAgg
{
    public class CityRepository : BaseRepository<City>, ICityRepository
    {
        public CityRepository(ShopContext context) : base(context)
        {
        }
    }
}
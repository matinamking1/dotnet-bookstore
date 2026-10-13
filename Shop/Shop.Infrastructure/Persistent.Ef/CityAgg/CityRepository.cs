using Shop.Domain.CityAgg;
using Shop.Domain.CityAgg.Repository;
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
using Shop.Domain.Geography.Cities.Services;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Infrastructure.DomainServices.Geography.Cities
{
    internal sealed class CityDomainService : ICityDomainService
    {
        private readonly ShopContext _context;

        public CityDomainService(ShopContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            _context = context;
        }

        public bool CityIsValidForState(long stateId, string name, long excludingCityId = 0) =>
            _context.States.Any(state => state.Id == stateId &&
                !_context.Cities.Any(city => city.Id != excludingCityId && city.StateId == stateId && city.Name == name));
    }
}

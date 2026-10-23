using Shop.Domain.Geography.Cities.Repository;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Geography.States.Repository;

namespace Shop.Application.Geography.Cities.Services
{
    internal sealed class CityDomainService : ICityDomainService
    {
        private readonly ICityRepository _cities;
        private readonly IStateRepository _states;

        public CityDomainService(ICityRepository cities, IStateRepository states)
        {
            ArgumentNullException.ThrowIfNull(cities);
            ArgumentNullException.ThrowIfNull(states);
            _cities = cities;
            _states = states;
        }

        public bool CityIsValidForState(long stateId, string name, long excludingCityId = 0) =>
            _states.Exists(state => state.Id == stateId) &&
            !_cities.Exists(city => city.StateId == stateId && city.Name == name && city.Id != excludingCityId);
    }
}
namespace Shop.Domain.Geography.Cities.Services
{
    public interface ICityDomainService
    {
        public bool CityIsValidForState(long stateId, string name, long excludingCityId = 0);
    }
}
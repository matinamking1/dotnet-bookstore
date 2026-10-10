namespace Shop.Domain.CityAgg.Services
{
    public interface ICityDomainService
    {
        public bool CityIsValidForState(long stateId, string name);
    }
}
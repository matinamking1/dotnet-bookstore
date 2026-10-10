using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.CityAgg.Services;

namespace Shop.Domain.CityAgg
{
    public class City : AggregateRoot
    {
        public string Name { get; private set; }
        public long StateId { get; private set; }

        public City(string name, long stateId, ICityDomainService service)
        {
            if (!service.CityIsValidForState(stateId, name))
            {
                throw new InvalidDomainException("این شهر برای این استان قبلا ثبت شده است");
            }

            Name = name;
            StateId = stateId;
        }

        public void Edit(string name, long stateId, ICityDomainService service)
        {
            if (!service.CityIsValidForState(stateId, name))
            {
                throw new InvalidDomainException("این شهر برای این استان قبلا ثبت شده است");
            }

            Name = name;
            StateId = stateId;
        }
    }
}
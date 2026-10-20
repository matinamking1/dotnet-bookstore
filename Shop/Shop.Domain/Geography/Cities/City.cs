using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Geography.Cities.Services;

namespace Shop.Domain.Geography.Cities
{
    public sealed class City : AggregateRoot
    {
        public string Name { get; private set; } = string.Empty;
        public long StateId { get; private set; }

        private City()
        {
        }

        public City(string name, long stateId, ICityDomainService service) => Edit(name, stateId, service);

        public void Edit(string name, long stateId, ICityDomainService service)
        {
            name = DomainGuard.Text(name, nameof(Name), 100);
            DomainGuard.Id(stateId, nameof(StateId));
            if (!service.CityIsValidForState(stateId, name, Id))
                throw new InvalidDomainException("استان نامعتبر یا شهر تکراری است");
            Name = name;
            StateId = stateId;
        }
    }
}
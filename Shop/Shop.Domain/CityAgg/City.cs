using Common.Domain;

namespace Shop.Domain.CityAgg
{
    public class City : AggregateRoot
    {
        public string Name { get; private set; }
        public long StateId { get; private set; }

        public City(string name, long stateId)
        {
            Name = name;
            StateId = stateId;
        }

        public void Edit(string name, long stateId)
        {
            Name = name;
            StateId = stateId;
        }
    }
}
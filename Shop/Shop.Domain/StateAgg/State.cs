using Common.Domain;

namespace Shop.Domain.StateAgg
{
    public class State : AggregateRoot
    {
        public string Name { get; private set; }

        public State(string name)
        {
            Name = name;
        }

        public void Edit(string name)
        {
            Name = name;
        }
    }
}
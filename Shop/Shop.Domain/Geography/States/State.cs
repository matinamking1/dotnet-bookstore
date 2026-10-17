using Common.Domain;

namespace Shop.Domain.Geography.States
{
    public sealed class State : AggregateRoot
    {
        public string Name { get; private set; }

        public State(string name)
        {
            Name = DomainGuard.Text(name, nameof(Name), 100);
        }

        public void Edit(string name)
        {
            Name = DomainGuard.Text(name, nameof(Name), 100);
        }
    }
}

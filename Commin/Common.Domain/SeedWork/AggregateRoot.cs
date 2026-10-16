namespace Common.Domain
{
    public abstract class AggregateRoot : BaseEntity
    {
        private readonly List<BaseDomainEvent> _domainEvents = new();
        public IReadOnlyList<BaseDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public void AddDomainEvent(BaseDomainEvent eventItem)
        {
            ArgumentNullException.ThrowIfNull(eventItem);
            _domainEvents.Add(eventItem);
        }

        public void RemoveDomainEvent(BaseDomainEvent eventItem) => _domainEvents.Remove(eventItem);
        public void ClearDomainEvents() => _domainEvents.Clear();
    }
}

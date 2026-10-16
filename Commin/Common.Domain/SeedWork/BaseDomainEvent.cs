namespace Common.Domain
{
    public abstract class BaseDomainEvent
    {
        public DateTime CreatedAt { get; } = DateTime.UtcNow;
    }
}

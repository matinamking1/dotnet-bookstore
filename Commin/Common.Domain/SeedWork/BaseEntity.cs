namespace Common.Domain
{
    public abstract class BaseEntity
    {
        public long Id { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public BaseEntity()
        {
            CreatedAt = DateTime.UtcNow;
        }
    }
}

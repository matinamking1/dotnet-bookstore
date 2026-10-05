using MediatR;

namespace Common.Domain
{
    public abstract class BaseDomainEvent : INotification
    {
        public DateTime CreatedAt { get; protected set; }

        public BaseDomainEvent()
        {
            CreatedAt = DateTime.Now;
        }
    }
}
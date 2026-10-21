using Common.Application;

namespace Shop.Application.Sales.Orders.Cancel
{
    public record CancelOrderCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long OrderId { get; private set; }

        public CancelOrderCommand(long userId, long orderId)
        {
            UserId = userId;
            OrderId = orderId;
        }
    }
}
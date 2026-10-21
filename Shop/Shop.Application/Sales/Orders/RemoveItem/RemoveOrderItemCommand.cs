using Common.Application;

namespace Shop.Application.Sales.Orders.RemoveItem
{
    public record RemoveOrderItemCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long OrderItemId { get; private set; }

        public RemoveOrderItemCommand(long userId, long orderItemId)
        {
            UserId = userId;
            OrderItemId = orderItemId;
        }
    }
}
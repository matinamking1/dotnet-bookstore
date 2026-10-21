using Common.Application;

namespace Shop.Application.Sales.Orders.Deliver
{
    public record DeliverOrderCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long OrderId { get; private set; }
        public long SellerId { get; private set; }

        public DeliverOrderCommand(long userId, long orderId, long sellerId)
        {
            UserId = userId;
            OrderId = orderId;
            SellerId = sellerId;
        }
    }
}
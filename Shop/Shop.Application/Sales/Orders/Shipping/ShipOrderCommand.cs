using Common.Application;

namespace Shop.Application.Sales.Orders.Shipping
{
    public record ShipOrderCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long OrderId { get; private set; }
        public long SellerId { get; private set; }
        public string TrackingCode { get; private set; }

        public ShipOrderCommand(long userId, long orderId, long sellerId, string trackingCode)
        {
            UserId = userId;
            OrderId = orderId;
            SellerId = sellerId;
            TrackingCode = trackingCode;
        }
    }
}
using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.Sales.Orders
{
    public sealed class OrderShipment : BaseEntity
    {
        public long OrderId { get; private set; }
        public long SellerId { get; private set; }
        public decimal ShippingCost { get; private set; }
        public ShipmentStatus Status { get; private set; }
        public string? TrackingCode { get; private set; }
        private OrderShipment() { }
        internal OrderShipment(long orderId, long sellerId, decimal cost)
        {
            OrderId = orderId;
            SellerId = sellerId;
            ShippingCost = DomainGuard.Amount(cost, nameof(ShippingCost), true);
        }

        internal void Ship(string trackingCode)
        {
            if (Status != ShipmentStatus.Pending) throw new InvalidDomainException("مرسوله قبلاً ارسال شده است");
            TrackingCode = DomainGuard.Text(trackingCode, nameof(TrackingCode), 100);
            Status = ShipmentStatus.Shipped;
        }

        internal void Deliver()
        {
            if (Status != ShipmentStatus.Shipped) throw new InvalidDomainException("مرسوله هنوز ارسال نشده است");
            Status = ShipmentStatus.Delivered;
        }
    }

    public enum ShipmentStatus { Pending, Shipped, Delivered }
    public enum PaymentStatus { NotStarted, Pending, Paid }
}

using Shop.Application.Sales.Orders.AddItem;
using Shop.Application.Sales.Orders.RemoveItem;
using Shop.Application.Sales.Orders.IncreaseItemQuantity;
using Shop.Application.Sales.Orders.DecreaseItemQuantity;
using Shop.Application.Sales.Orders.Checkout;
using Shop.Application.Sales.Orders.Cancel;
using Shop.Application.Sales.Orders.ExpireReservation;
using Shop.Application.Sales.Orders.ConfirmPayment;
using Shop.Application.Sales.Orders.Ship;
using Shop.Application.Sales.Orders.Deliver;

namespace Test.Application.Sales.Orders.Support
{
    internal sealed class OrderCommandInput
    {
        public long UserId { get; set; } = 7;
        public long OrderId { get; set; } = 100;
        public long SellerId { get; set; } = 42;
        public long ListingId { get; set; } = 84;
        public long ItemId { get; set; } = 8;
        public int Count { get; set; } = 1;
        public long CityId { get; set; } = 1;
        public string PostalCode { get; set; } = "1234567890";
        public string PostalAddress { get; set; } = "Postal address";
        public string PhoneNumber { get; set; } = "09123456789";
        public string Name { get; set; } = "Name";
        public string Family { get; set; } = "Family";
        public string NationalCode { get; set; } = "1234567891";
        public string PaymentReference { get; set; } = "verified-reference";
        public string TrackingCode { get; set; } = "tracking-code";
        public AddOrderItemCommand AddItem() => new(UserId, ListingId, Count);
        public RemoveOrderItemCommand RemoveItem() => new(UserId, ItemId);
        public IncreaseOrderItemQuantityCommand IncreaseItemQuantity() => new(UserId, ItemId, Count);
        public DecreaseOrderItemQuantityCommand DecreaseItemQuantity() => new(UserId, ItemId, Count);

        public CheckoutOrderCommand Checkout() => new(UserId, OrderId, CityId, PostalCode, PostalAddress, PhoneNumber,
            Name, Family, NationalCode);

        public CancelOrderCommand Cancel() => new(UserId, OrderId);
        public ExpireOrderReservationCommand ExpireReservation() => new(OrderId);
        public ConfirmOrderPaymentCommand ConfirmPayment() => new(OrderId, PaymentReference);
        public ShipOrderCommand Ship() => new(UserId, OrderId, SellerId, TrackingCode);
        public DeliverOrderCommand Deliver() => new(UserId, OrderId, SellerId);
    }
}
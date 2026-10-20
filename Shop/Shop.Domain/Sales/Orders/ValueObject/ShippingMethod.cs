namespace Shop.Domain.Sales.Orders.ValueObject
{
    public sealed record ShippingMethod
    {
        public string ShippingType => ShipingType;
        public string ShipingType { get; private set; }
        public decimal ShippingCost { get; private set; }

        public ShippingMethod(string shipingType, decimal shippingCost)
        {
            ShipingType = DomainGuard.Text(shipingType, nameof(ShipingType), 100);
            ShippingCost = DomainGuard.Amount(shippingCost, nameof(ShippingCost), true);
        }
    }
}
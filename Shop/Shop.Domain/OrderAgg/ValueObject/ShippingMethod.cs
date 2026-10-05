namespace Shop.Domain.OrderAgg.ValueObject
{
    public record ShippingMethod
    {
        public string ShipingType { get; private set; }
        public double ShippingCost { get; private set; }

        public ShippingMethod(string shipingType, double shippingCost)
        {
            ShipingType = shipingType;
            ShippingCost = shippingCost;
        }
    }
}
namespace Shop.Domain.OrderAgg.ValueObject
{
    public record ShippingMethod
    {
        public string ShipingType { get; private set; }
        public int ShippingCost { get; private set; }

        public ShippingMethod(string shipingType, int shippingCost)
        {
            ShipingType = shipingType;
            ShippingCost = shippingCost;
        }
    }
}
namespace Shop.Query.Sales.Orders.Show.DTOs
{
    public sealed record ShippingMethodDto(string ShippingType, decimal ShippingCost)
    {
        public string ShipingType => ShippingType;
    }
}
using Shop.Domain.Sales.Orders.Enums;

namespace Shop.Query.Orders.DTOs
{
    public sealed record DiscountDto(string DiscountTitle, decimal DiscountAmount);
    public sealed record ShippingMethodDto(string ShippingType, decimal ShippingCost)
    {
        public string ShipingType => ShippingType;
    }
    public sealed record OrderAddressDto(long CityId, string PostalCode, string PostalAddress, string PhoneNumber,
        string Name, string Family, string NationalCode);
    public sealed record OrderShipmentDto(long Id, long SellerId, decimal ShippingCost, ShipmentStatus Status, string? TrackingCode);
}

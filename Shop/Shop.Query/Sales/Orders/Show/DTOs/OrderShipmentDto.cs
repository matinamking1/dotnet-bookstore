using Shop.Domain.Sales.Orders.Enums;

namespace Shop.Query.Sales.Orders.Show.DTOs
{
    public sealed record OrderShipmentDto(
        long Id,
        long SellerId,
        decimal ShippingCost,
        ShipmentStatus Status,
        string? TrackingCode);
}
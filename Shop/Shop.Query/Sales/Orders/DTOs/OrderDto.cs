using Shop.Domain.Sales.Orders;
using Common.Query;
using Shop.Domain.Sales.Orders.Enums;

namespace Shop.Query.Orders.DTOs
{
    public class OrderDto : AbstractDto
    {
        public long UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public OrderStatus OrderStatus { get; set; }
        public DiscountDto? Discount { get; set; }
        public OrderAddressDto? OrderAddress { get; set; }
        public ShippingMethodDto? ShippingMethod { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = new();
        public PaymentStatus PaymentStatus { get; set; }
        public decimal TotalPrice { get; set; }
        public List<OrderShipmentDto> Shipments { get; set; } = new();
        public DateTime? UpdatedAt { get; set; }
    }
}
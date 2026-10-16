using Common.Query;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Sales.Orders.ValueObject;

namespace Shop.Query.Orders.DTOs
{
    public class OrderDto : AbstractDto
    {
        public long UserId { get; set; }
        public string UserFullName { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public Discount? Discount { get; set; }
        public OrderAddress? OrderAddress { get; set; }
        public ShippingMethod? ShippingMethod { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
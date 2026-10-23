using Common.Query.Dtos;
using Shop.Domain.Sales.Orders.Enums;

namespace Shop.Query.Sales.Orders.Index.DTOs
{
    public class OrderFilterDto : BaseDto
    {
        public long UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;
        public OrderStatus OrderStatus { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalItemCount { get; set; }
        public string? ShipingType { get; set; }
    }
}
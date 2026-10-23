using Common.Query.Dtos;
using Common.Query;
using Shop.Domain.Sales.Orders.Enums;

namespace Shop.Query.Orders.DTOs.Filter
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
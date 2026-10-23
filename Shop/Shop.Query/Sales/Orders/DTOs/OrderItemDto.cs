using Common.Query.Dtos;
using Common.Query;

namespace Shop.Query.Orders.DTOs
{
    public class OrderItemDto : BaseDto
    {
        public ProductOrderItemDto ProductOrderItem { get; set; } = new();
        public string ShopName { get; set; } = string.Empty;
        public long OrderId { get; set; }
        public long InventoryId { get; set; }
        public decimal Price { get; set; }
        public int Count { get; set; }
        public decimal TotalPrice => Count * Price;
    }
}
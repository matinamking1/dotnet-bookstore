using Common.Query;

namespace Shop.Query.Orders.DTOs
{
    public class OrderItemDto : AbstractDto
    {
        public ProductOrderItemDto ProductOrderItem { get; set; }
        public string ShopName { get; set; }
        public long OrderId { get; set; }
        public long InventoryId { get; set; }
        public decimal Price { get; set; }
        public int Count { get; set; }
        public decimal TotalPrice => Count * Price;
    }
}
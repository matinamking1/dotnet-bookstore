using Common.Query;

namespace Shop.Query.Orders.DTOs
{
    public class ProductOrderItemDto : AbstractDto
    {
        public string ProductTitle { get; set; }
        public string Slug { get; set; }
        public string ImageName { get; set; }
    }
}
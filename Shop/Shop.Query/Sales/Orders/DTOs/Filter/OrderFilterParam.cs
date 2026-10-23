using Common.Query.Pagination;
using Shop.Domain.Sales.Orders.Enums;

namespace Shop.Query.Orders.DTOs.Filter
{
    public class OrderFilterParam : PaginationParameters
    {
        public long? UserId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public OrderStatus? OrderStatus { get; set; }
    }
}
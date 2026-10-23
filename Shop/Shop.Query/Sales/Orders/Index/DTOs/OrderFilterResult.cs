using Shop.Query.Sales.Orders.Index.Filters;
using Common.Query.Pagination;

namespace Shop.Query.Sales.Orders.Index.DTOs
{
    public class OrderFilterResult : PagedFilterResult<OrderFilterDto, OrderFilterParam>
    {
    }
}
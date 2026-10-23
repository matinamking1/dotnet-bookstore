using Shop.Query.Sales.Orders.Index.DTOs;
using Shop.Query.Sales.Orders.Index.Filters;
using Common.Query;

namespace Shop.Query.Sales.Orders.Index
{
    public class GetOrdersQuery : PagedQuery<OrderFilterResult, OrderFilterParam>
    {
        public GetOrdersQuery(OrderFilterParam filterParams) : base(filterParams)
        {
        }
    }
}
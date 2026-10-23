using Shop.Query.Sales.Orders.Show.DTOs;
using Common.Query;

namespace Shop.Query.Sales.Orders.Show
{
    public sealed record GetOrderByIdQuery(long OrderId, long UserId) : IQuery<OrderDto?>;
}
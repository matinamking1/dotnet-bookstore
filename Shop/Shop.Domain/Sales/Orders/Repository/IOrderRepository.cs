using Common.Domain.Repository;

namespace Shop.Domain.Sales.Orders.Repository
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        public Task<Order?> CurrentOrderBy(long userId, CancellationToken cancellationToken = default);
    }
}
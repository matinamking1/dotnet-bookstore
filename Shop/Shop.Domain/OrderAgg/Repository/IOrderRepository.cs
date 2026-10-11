using Common.Domain.Repository;

namespace Shop.Domain.OrderAgg.Repository
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        public Task<Order?> CurrentOrderBy(long userId);
    }
}
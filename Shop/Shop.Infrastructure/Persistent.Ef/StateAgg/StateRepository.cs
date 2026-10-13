using Shop.Domain.StateAgg;
using Shop.Domain.StateAgg.Repository;
using Shop.Infrastructure._Utilities;

namespace Shop.Infrastructure.Persistent.Ef.StateAgg
{
    public class StateRepository : BaseRepository<State>, IStateRepository
    {
        public StateRepository(ShopContext context) : base(context)
        {
        }
    }
}
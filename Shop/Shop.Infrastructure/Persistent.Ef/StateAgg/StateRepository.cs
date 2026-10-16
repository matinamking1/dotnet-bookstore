using Shop.Domain.Geography.States;
using Shop.Domain.Geography.States.Repository;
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
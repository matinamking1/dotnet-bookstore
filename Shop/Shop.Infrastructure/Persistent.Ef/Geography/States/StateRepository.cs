using Shop.Domain.Geography.States;
using Shop.Domain.Geography.States.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;

namespace Shop.Infrastructure.Persistent.Ef.Geography.States
{
    public class StateRepository : BaseRepository<State>, IStateRepository
    {
        public StateRepository(ShopContext context) : base(context)
        {
        }
    }
}
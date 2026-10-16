using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;

namespace Shop.Infrastructure.Persistent.Ef.Identity.Roles
{
    internal class RoleRepository : BaseRepository<Role>, IRoleRepository
    {
        public RoleRepository(ShopContext context) : base(context)
        {
        }
    }
}
using Common.Domain;
using Shop.Domain.UserAgg.Enums;

namespace Shop.Domain.RoleAgg
{
    public class RolePermission : BaseEntity
    {
        public long RoleId;
        public Permission Permission { get; private set; }

        public RolePermission(long roleId, Permission permission)
        {
            RoleId = roleId;
            Permission = permission;
        }
    }
}
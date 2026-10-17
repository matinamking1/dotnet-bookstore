using Common.Domain;
using Shop.Domain.Identity.Roles.Enums;

namespace Shop.Domain.Identity.Roles
{
    public sealed class RolePermission : BaseEntity
    {
        public long RoleId { get; internal set; }
        public Permission Permission { get; private set; }

        public RolePermission(Permission permission)
        {
            Permission = DomainGuard.EnumValue(permission);
        }
    }
}

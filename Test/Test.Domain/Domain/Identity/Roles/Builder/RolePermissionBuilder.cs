using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Enums;

namespace Test.Domain.Domain.Identity.Roles.Builder
{
    internal sealed class RolePermissionBuilder
    {
        private Permission _permission = Permission.ManageCatalog;

        public RolePermissionBuilder SetPermission(Permission permission)
        {
            _permission = permission;
            return this;
        }

        public RolePermission Build()
        {
            return new RolePermission(_permission);
        }
    }
}
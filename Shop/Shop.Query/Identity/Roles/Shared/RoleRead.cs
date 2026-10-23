using Shop.Query.Identity.Roles.Shared.DTOs;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Query.Identity.Roles.Shared
{
    internal static class RoleRead
    {
        public static IQueryable<RoleDto> Query(ShopContext context) => context.Roles.Select(x => new RoleDto
        {
            Id = x.Id, Title = x.Title,
            Permissions = x.RolePermissions.OrderBy(p => p.Permission).Select(p => p.Permission).ToList()
        });
    }
}
using Shop.Query.Identity.Roles.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Identity.Roles.Show
{
    public sealed record GetRoleByIdQuery(long RoleId) : IQuery<RoleDto?>;
}
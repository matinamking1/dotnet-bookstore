using Shop.Query.Identity.Roles.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Identity.Roles.Index
{
    public sealed record GetRolesQuery(int Page = 1, int Take = 20) : IQuery<PagedResult<RoleDto>>;
}
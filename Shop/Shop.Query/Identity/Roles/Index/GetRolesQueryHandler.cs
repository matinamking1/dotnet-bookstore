using Shop.Query.Identity.Roles.Shared;
using Shop.Query.Identity.Roles.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Identity.Roles.Index
{
    public sealed class GetRolesQueryHandler : IQueryHandler<GetRolesQuery, PagedResult<RoleDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;

        public GetRolesQueryHandler(ShopContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public async Task<PagedResult<RoleDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
        {
            _access.RequireAdministrator(Shop.Domain.Identity.Roles.Enums.Permission.ManageRoles);
            return await ReadPaging.Read(RoleRead.Query(_context).OrderBy(x => x.Id), request.Page, request.Take,
                cancellationToken);
        }
    }
}
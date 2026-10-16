using Common.Query;
using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Identity.Roles
{
    public sealed class RoleDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<Shop.Domain.Identity.Roles.Enums.Permission> Permissions { get; set; } = new();
    }
    public sealed record GetRolesQuery(int Page=1,int Take=20) : IQuery<PagedResult<RoleDto>>;
    public sealed record GetRoleByIdQuery(long RoleId) : IQuery<RoleDto?>;
    internal static class RoleRead
    {
        public static IQueryable<RoleDto> Query(ShopContext context) => context.Roles.Select(x => new RoleDto
        { Id=x.Id,Title=x.Title,Permissions=x.RolePermissions.OrderBy(p => p.Permission).Select(p => p.Permission).ToList() });
    }
    public sealed class GetRolesQueryHandler : IQueryHandler<GetRolesQuery, PagedResult<RoleDto>>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetRolesQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<PagedResult<RoleDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
        {
            _access.RequireAdministrator();
            return await ReadPaging.Read(RoleRead.Query(_context).OrderBy(x => x.Id),request.Page,request.Take,cancellationToken);
        }
    }
    public sealed class GetRoleByIdQueryHandler : IQueryHandler<GetRoleByIdQuery, RoleDto?>
    {
        private readonly ShopContext _context;
        private readonly QueryAccess _access;
        
        public GetRoleByIdQueryHandler(ShopContext context, QueryAccess access) { _context = context; _access = access; }
        public async Task<RoleDto?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            _access.RequireAdministrator(); QueryInput.Id(request.RoleId); cancellationToken.ThrowIfCancellationRequested();
            return await RoleRead.Query(_context).SingleOrDefaultAsync(x => x.Id==request.RoleId,cancellationToken);
        }
    }
}

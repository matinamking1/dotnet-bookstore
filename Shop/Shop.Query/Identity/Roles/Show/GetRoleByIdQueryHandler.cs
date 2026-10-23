using Common.Query;
using Dapper;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Infrastructure.Persistence;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.Identity.Roles.Shared.DTOs;
using Shop.Query.Security;
using Shop.Query.Shared;

namespace Shop.Query.Identity.Roles.Show
{
    public sealed class GetRoleByIdQueryHandler : IQueryHandler<GetRoleByIdQuery, RoleDto?>
    {
        private readonly DapperContext _context;
        private readonly QueryAccess _access;

        public GetRoleByIdQueryHandler(DapperContext context, QueryAccess access)
        {
            _context = context;
            _access = access;
        }

        public async Task<RoleDto?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            _access.RequireAdministrator(Shop.Domain.Identity.Roles.Enums.Permission.ManageRoles);
            QueryInput.Id(request.RoleId);
            cancellationToken.ThrowIfCancellationRequested();
            var sql = $"""
                       SELECT Id, Title
                       FROM {DatabaseTables.Roles.QualifiedName}
                       WHERE Id = @RoleId;

                       SELECT [Permission]
                       FROM {DatabaseTables.RolePermissions.QualifiedName}
                       WHERE RoleId = @RoleId
                       ORDER BY [Permission];
                       """;
            var command = new CommandDefinition(sql, new { request.RoleId },
                cancellationToken: cancellationToken);
            using var connection = _context.CreateConnection();
            using var results = await connection.QueryMultipleAsync(command);
            var role = await results.ReadSingleOrDefaultAsync<RoleDto>();
            if (role == null) return null;
            role.Permissions = (await results.ReadAsync<Permission>()).ToList();
            return role;
        }
    }
}
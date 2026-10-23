using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Identity.Roles.Create;
using Shop.Application.Identity.Roles.Edit;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Identity.Roles.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Identity.Roles.Index;
using Shop.Query.Identity.Roles.Shared.DTOs;
using Shop.Query.Identity.Roles.Show;

namespace Shop.Presentation.Facade.Identity.Roles
{
    internal sealed class RoleFacade : IRoleFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public RoleFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageRoles);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateRoleCommand { Title = request.Title, Permission = request.Permission }, cancellationToken);
        }

        public async Task<OperationResult> EditRoleAsync(long roleId, EditRoleRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageRoles);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditRoleCommand { RoleId = roleId, Title = request.Title, Permission = request.Permission }, cancellationToken);
        }

        public async Task<PagedResult<RoleDto>> GetRolesAsync(int page, int take, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageRoles);
            return await _sender.Send(new GetRolesQuery(page, take), cancellationToken);
        }

        public async Task<RoleDto?> GetRoleByIdAsync(long roleId, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageRoles);
            return await _sender.Send(new GetRoleByIdQuery(roleId), cancellationToken);
        }

    }
}

using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Identity.Roles.Requests;
using Shop.Query.Identity.Roles.Shared.DTOs;

namespace Shop.Presentation.Facade.Identity.Roles
{
    public interface IRoleFacade
    {
        Task<OperationResult> CreateRoleAsync(CreateRoleRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditRoleAsync(long roleId, EditRoleRequest request, CancellationToken cancellationToken);
        Task<PagedResult<RoleDto>> GetRolesAsync(int page, int take, CancellationToken cancellationToken);
        Task<RoleDto?> GetRoleByIdAsync(long roleId, CancellationToken cancellationToken);
    }
}

using Common.Application;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Identity.Roles.Services;

namespace Shop.Application.Identity.Roles.Edit
{
    public class EditRoleCommandHandler : IBaseCommandHandler<EditRoleCommand>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IRoleDomainService _roleDomainService;

        public EditRoleCommandHandler(IRoleRepository roleRepository, IRoleDomainService roleDomainService)
        {
            _roleRepository = roleRepository;
            _roleDomainService = roleDomainService;
        }

        public async Task<OperationResult> Handle(EditRoleCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var role = await _roleRepository.GetTracking(request.RoleId, cancellationToken);

            if (role == null)
            {
                return OperationResult.NotFound();
            }


            var rolePermissions = new List<RolePermission>();

            request.Permission.ForEach(permission => rolePermissions.Add(new RolePermission(permission)));

            role.Edit(request.Title, _roleDomainService);
            role.AddPermissions(rolePermissions);

            cancellationToken.ThrowIfCancellationRequested();

            await _roleRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}

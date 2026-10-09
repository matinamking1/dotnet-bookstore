using Common.Application;
using Shop.Domain.RoleAgg;
using Shop.Domain.RoleAgg.Repository;

namespace Shop.Application.Roles.Edit
{
    public class EditRoleCommandHandler : IBaseCommandHandler<EditRoleCommand>
    {
        private readonly IRoleRepository _roleRepository;

        public EditRoleCommandHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<OperationResult> Handle(EditRoleCommand request, CancellationToken cancellationToken)
        {
            var role = await _roleRepository.GetTracking(request.RoleId);

            if (role == null)
            {
                return OperationResult.NotFound();
            }


            var rolePermissions = new List<RolePermission>();

            request.Permission.ForEach(permission => rolePermissions.Add(new RolePermission(permission)));

            role.Edit(request.Title);
            role.AddPermissions(rolePermissions);

            await _roleRepository.Save();

            return OperationResult.Success();
        }
    }
}
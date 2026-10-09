using Common.Application;
using Shop.Domain.RoleAgg;
using Shop.Domain.RoleAgg.Repository;
using Shop.Domain.RoleAgg.Services;

namespace Shop.Application.Roles.Create
{
    public class CreateRoleCommandHandler : IBaseCommandHandler<CreateRoleCommand>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IRoleDomainService _domainService;

        public CreateRoleCommandHandler(IRoleRepository roleRepository, IRoleDomainService domainService)
        {
            _roleRepository = roleRepository;
            _domainService = domainService;
        }

        public async Task<OperationResult> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var rolePermissions = new List<RolePermission>();

            request.Permission.ForEach(permission => rolePermissions.Add(new RolePermission(permission)));

            var role = new Role(request.Title, rolePermissions, _domainService);

            await _roleRepository.AddAsync(role);
            await _roleRepository.Save();

            return OperationResult.Success();
        }
    }
}
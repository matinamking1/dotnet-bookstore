using Common.Application;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Identity.Roles.Services;

namespace Shop.Application.Identity.Roles.Create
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
            cancellationToken.ThrowIfCancellationRequested();
            var rolePermissions = new List<RolePermission>();

            request.Permission.ForEach(permission => rolePermissions.Add(new RolePermission(permission)));

            var role = new Role(request.Title, rolePermissions, _domainService);

            await _roleRepository.AddAsync(role, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _roleRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
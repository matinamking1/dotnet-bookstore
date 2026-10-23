using Common.Application;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Identity.Roles.Repository;
namespace Shop.Application.Customers.Users.SetRoles
{
    public sealed class SetUserRolesCommandHandler : IBaseCommandHandler<SetUserRolesCommand>
    {
        private readonly IUserRepository _users;
        private readonly IRoleRepository _roles;
        public SetUserRolesCommandHandler(IUserRepository users, IRoleRepository roles)
        {
            _users = users;
            _roles = roles;
        }
        public async Task<OperationResult> Handle(SetUserRolesCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var user = await _users.GetTracking(request.UserId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null) return OperationResult.NotFound();
            foreach (var roleId in request.RoleIds)
            {
                var exists = await _roles.ExistsAsync(role => role.Id == roleId, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                if (!exists) return OperationResult.NotFound();
            }
            cancellationToken.ThrowIfCancellationRequested();
            user.SetRole(request.RoleIds.Select(id => new UserRole(id)).ToList());
            await _users.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}

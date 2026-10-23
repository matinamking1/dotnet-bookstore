using Common.Application;
namespace Shop.Application.Customers.Users.SetRoles
{
    public sealed record SetUserRolesCommand(long UserId, IReadOnlyList<long> RoleIds) : IBaseCommand;
}

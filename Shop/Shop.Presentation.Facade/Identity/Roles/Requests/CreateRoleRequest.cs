using Shop.Domain.Identity.Roles.Enums;

namespace Shop.Presentation.Facade.Identity.Roles.Requests
{
    public sealed record CreateRoleRequest(string Title, List<Permission> Permission)
    {
        public override string ToString() => "CreateRoleRequest { [redacted] }";
    }
}

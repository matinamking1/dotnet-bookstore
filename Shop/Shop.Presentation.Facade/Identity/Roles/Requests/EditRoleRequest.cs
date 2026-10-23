using Shop.Domain.Identity.Roles.Enums;

namespace Shop.Presentation.Facade.Identity.Roles.Requests
{
    public sealed record EditRoleRequest(string Title, List<Permission> Permission)
    {
        public override string ToString() => "EditRoleRequest { [redacted] }";
    }
}

using Common.Application;
using Shop.Domain.Identity.Roles.Enums;

namespace Shop.Application.Identity.Roles.Edit
{
    public record EditRoleCommand : IBaseCommand
    {
        public long RoleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<Permission> Permission { get; set; } = new();
    }
}
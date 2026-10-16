using Common.Application;
using Shop.Domain.Identity.Roles.Enums;

namespace Shop.Application.Roles.Edit
{
    public record EditRoleCommand : IBaseCommand
    {
        public long RoleId { get; set; }
        public string Title { get; set; }
        public List<Permission> Permission { get; set; }
    }
}
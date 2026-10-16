using Common.Application;
using Shop.Domain.Identity.Roles.Enums;

namespace Shop.Application.Identity.Roles.Create
{
    public record CreateRoleCommand : IBaseCommand
    {
        public string Title { get; set; } = string.Empty;
        public List<Permission> Permission { get; set; } = new();
    }
}
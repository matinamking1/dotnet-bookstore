using Common.Application;
using Shop.Domain.Identity.Roles.Enums;

namespace Shop.Application.Roles.Create
{
    public record CreateRoleCommand : IBaseCommand
    {
        public string Title { get; set; }
        public List<Permission> Permission { get; set; }
    }
}
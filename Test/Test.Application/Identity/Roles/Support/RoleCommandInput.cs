using Shop.Application.Identity.Roles.Create;
using Shop.Application.Identity.Roles.Edit;
using Shop.Domain.Identity.Roles.Enums;

namespace Test.Application.Identity.Roles.Support
{
    internal sealed class RoleCommandInput
    {
        public long RoleId { get; set; } = 42;
        public string Title { get; set; } = "Librarian";
        public List<Permission> Permissions { get; set; } = new() { Permission.ManageCatalog };
        public CreateRoleCommand Create() => new() { Title = Title, Permission = Permissions };
        public EditRoleCommand Edit() => new() { RoleId = RoleId, Title = Title, Permission = Permissions };
    }
}
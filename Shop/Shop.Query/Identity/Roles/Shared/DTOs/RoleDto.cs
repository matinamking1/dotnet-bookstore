namespace Shop.Query.Identity.Roles.Shared.DTOs
{
    public sealed class RoleDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<Shop.Domain.Identity.Roles.Enums.Permission> Permissions { get; set; } = new();
    }
}
namespace Shop.Query.Customers.Users.Show.DTOs
{
    public sealed class UserProfileDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Family { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string AvatarName { get; set; } = string.Empty;
        public Shop.Domain.Customers.Users.Enums.Gender Gender { get; set; }
        public List<UserAddressDto> Addresses { get; set; } = new();
        public List<long> RoleIds { get; set; } = new();
    }
}
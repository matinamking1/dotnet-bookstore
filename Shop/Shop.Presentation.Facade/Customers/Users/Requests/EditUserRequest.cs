using Microsoft.AspNetCore.Http;
using Shop.Domain.Customers.Users.Enums;

namespace Shop.Presentation.Facade.Customers.Users.Requests
{
    public sealed record EditUserRequest(string Name, string Family, string PhoneNumber, string Email, Gender Gender, IFormFile? AvatarName)
    {
        public override string ToString() => "EditUserRequest { [redacted] }";
    }
}

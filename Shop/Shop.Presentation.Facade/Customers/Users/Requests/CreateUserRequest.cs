using Shop.Domain.Customers.Users.Enums;

namespace Shop.Presentation.Facade.Customers.Users.Requests
{
    public sealed record CreateUserRequest(string Name, string Family, string PhoneNumber, string Email, string Password, Gender Gender)
    {
        public override string ToString() => "CreateUserRequest { [redacted] }";
    }
}

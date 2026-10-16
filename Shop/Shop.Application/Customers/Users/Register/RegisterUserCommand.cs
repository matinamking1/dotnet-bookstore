using Common.Application;

namespace Shop.Application.Customers.Users.Register
{
    public record RegisterUserCommand : IBaseCommand
    {
        public string Email { get; private set; }
        public string Password { get; private set; }

        public RegisterUserCommand(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }
}
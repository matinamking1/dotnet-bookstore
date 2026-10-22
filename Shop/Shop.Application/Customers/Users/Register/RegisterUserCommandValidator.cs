using FluentValidation;
using Shop.Application.Customers.Users.Validation;

namespace Shop.Application.Customers.Users.Register
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().ValidUserEmail();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(30);
        }
    }
}

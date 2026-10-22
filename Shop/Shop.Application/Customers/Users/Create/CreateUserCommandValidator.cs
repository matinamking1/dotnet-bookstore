using FluentValidation;
using Shop.Application.Customers.Users.Validation;

namespace Shop.Application.Customers.Users.Create
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty()
                .Must(value => value == null || value.Trim().Length <= 80)
                .WithMessage("نام نباید بیش از ۸۰ نویسه باشد");
            RuleFor(x => x.Family).NotEmpty()
                .Must(value => value == null || value.Trim().Length <= 80)
                .WithMessage("نام خانوادگی نباید بیش از ۸۰ نویسه باشد");
            RuleFor(x => x.PhoneNumber).NotEmpty().ValidUserPhone();
            RuleFor(x => x.Gender).IsInEnum();
            RuleFor(x => x.Email).NotEmpty().ValidUserEmail();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(30);
        }
    }
}

using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Customers.Users.Register
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.Email).MaximumLength(256);
            RuleFor(x => x.Password).MaximumLength(30);

            RuleFor(x => x.Email)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("ایمیل"))
                .EmailAddress()
                .WithMessage("ایمیل نامعتبر است");

            RuleFor(x => x.Password)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("گذرواژه"))
                .MinimumLength(8)
                .WithMessage("حداقل شامل 8 کاراکتر")
                .MaximumLength(30)
                .WithMessage("حداکثر شامل 30 کاراکتر");
        }
    }
}
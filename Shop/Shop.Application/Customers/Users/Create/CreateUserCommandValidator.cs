using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Customers.Users.Create
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Name).MaximumLength(80);
            RuleFor(x => x.Family).MaximumLength(80);
            RuleFor(x => x.Email).MaximumLength(256);
            RuleFor(x => x.Password).MaximumLength(30);
            RuleFor(x => x.Gender).IsInEnum();

            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("نام"));

            RuleFor(x => x.Family)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("فامیل"));

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("شماره تلفن"))
                .ValidPhoneNumber();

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
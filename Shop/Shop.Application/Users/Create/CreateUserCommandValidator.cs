using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Users.Create
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("نام"));

            RuleFor(x => x.Family)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("فامیل"));

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("شماره تلفن"))
                .ValidPhoneNumber();

            RuleFor(x => x.Email)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("ایمیل"))
                .EmailAddress()
                .WithMessage("ایمیل نامعتبر است");

            RuleFor(x => x.Password)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("گذرواژه"))
                .MinimumLength(8)
                .WithMessage("حداقل شامل 8 کاراکتر")
                .MaximumLength(30)
                .WithMessage("حداکثر شامل 30 کاراکتر");
        }
    }
}
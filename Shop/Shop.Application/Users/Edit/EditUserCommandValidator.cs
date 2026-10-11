using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Users.Edit
{
    public class EditUserCommandValidator : AbstractValidator<EditUserCommand>
    {
        public EditUserCommandValidator()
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

            RuleFor(x => x.AvatarName)
                .JustImageFile();
        }
    }
}
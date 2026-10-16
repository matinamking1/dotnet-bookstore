using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Customers.Users.Edit
{
    public class EditUserCommandValidator : AbstractValidator<EditUserCommand>
    {
        public EditUserCommandValidator(Common.Application.Files.IFileContentValidator fileContentValidator)
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Name).MaximumLength(80);
            RuleFor(x => x.Family).MaximumLength(80);
            RuleFor(x => x.Email).MaximumLength(256);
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

            RuleFor(x => x.AvatarName)
                .ValidImageFile(fileContentValidator);
        }
    }
}
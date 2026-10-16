using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Customers.Users.EditAddress
{
    public class EditAddressUserCommandValidator : AbstractValidator<EditAddressUserCommand>
    {
        public EditAddressUserCommandValidator()
        {
            RuleFor(x => x.UserGeneralInformationId).GreaterThan(0);
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.CityId).GreaterThan(0);
            RuleFor(x => x.PostalAddress).MaximumLength(500);
            RuleFor(x => x.Name).MaximumLength(50);
            RuleFor(x => x.Family).MaximumLength(50);

            RuleFor(x => x.PostalCode)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("کدپستی"))
                .Length(10)
                .WithMessage("کد پستی باید دقیقاً ۱۰ رقم باشد.")
                .Matches(@"^[0-9]{10}$")
                .WithMessage("کد پستی باید فقط شامل ارقام باشد.");

            RuleFor(x => x.PostalAddress)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("آدرس پستی"))
                .MaximumLength(500)
                .WithMessage("آدرس پستی نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("تلفن"))
                .ValidPhoneNumber();

            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("نام"))
                .MaximumLength(50)
                .MinimumLength(2)
                .WithMessage("تعداد کاراکتر نامعبتر است");

            RuleFor(x => x.Family)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("فامیل"))
                .MaximumLength(50)
                .MinimumLength(2)
                .WithMessage("تعداد کاراکتر نامعبتر است");

            RuleFor(x => x.NationalCode)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("کد ملی"))
                .ValidNationalId();
        }
    }
}
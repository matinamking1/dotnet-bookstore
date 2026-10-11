using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Users.AddAddress
{
    public class AddAddressUserCommandValidator : AbstractValidator<AddAddressUserCommand>
    {
        public AddAddressUserCommandValidator()
        {
            RuleFor(x => x.PostalCode)
                .NotEmpty()
                .WithMessage(ValidationMessages.required("کدپستی"))
                .Length(10)
                .WithMessage("کد پستی باید دقیقاً ۱۰ رقم باشد.")
                .Matches(@"^[0-9]{10}$")
                .WithMessage("کد پستی باید فقط شامل ارقام باشد.");

            RuleFor(x => x.PostalAddress)
                .NotEmpty()
                .WithMessage(ValidationMessages.required("آدرس پستی"))
                .MaximumLength(500)
                .WithMessage("آدرس پستی نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage(ValidationMessages.required("تلفن"))
                .ValidPhoneNumber();

            RuleFor(x => x.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("نام"))
                .MaximumLength(50)
                .MinimumLength(2)
                .WithMessage("تعداد کاراکتر نامعبتر است");

            RuleFor(x => x.Family)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("فامیل"))
                .MaximumLength(50)
                .MinimumLength(2)
                .WithMessage("تعداد کاراکتر نامعبتر است");

            RuleFor(x => x.NationalCode)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("کد ملی"))
                .ValidNationalId();
        }
    }
}
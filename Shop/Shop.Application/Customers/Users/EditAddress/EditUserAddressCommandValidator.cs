using Common.Application.Validation;
using FluentValidation;
using Shop.Application.Customers.Users.Validation;

namespace Shop.Application.Customers.Users.EditAddress
{
    public class EditUserAddressCommandValidator : AbstractValidator<EditUserAddressCommand>
    {
        public EditUserAddressCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.CityId).GreaterThan(0);
            RuleFor(x => x.UserGeneralInformationId).GreaterThan(0);
            RuleFor(x => x.PostalAddress).NotEmpty()
                .Must(value => value == null || value.Trim().Length <= 500)
                .WithMessage("آدرس پستی نباید بیش از ۵۰۰ نویسه باشد");
            RuleFor(x => x.Name).NotEmpty()
                .Must(value => value == null || value.Trim().Length is >= 2 and <= 50)
                .WithMessage("نام باید بین ۲ تا ۵۰ نویسه باشد");
            RuleFor(x => x.Family).NotEmpty()
                .Must(value => value == null || value.Trim().Length is >= 2 and <= 50)
                .WithMessage("نام خانوادگی باید بین ۲ تا ۵۰ نویسه باشد");
            RuleFor(x => x.PostalCode).NotEmpty()
                .Must(value => value != null && value.Length == 10 && value.All(char.IsAsciiDigit))
                .WithMessage("کد پستی باید دقیقاً ۱۰ رقم باشد");
            RuleFor(x => x.PhoneNumber).NotEmpty().ValidUserPhone();
            RuleFor(x => x.NationalCode).NotEmpty().ValidNationalId();
        }
    }
}

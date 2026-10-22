using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Marketplace.Sellers.Create
{
    public class CreateSellerCommandValidator : AbstractValidator<CreateSellerCommand>
    {
        public CreateSellerCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.ShopName).Must(name => name == null || name.Trim().Length <= 200)
                .WithMessage("حداکثر طول نام فروشگاه ۲۰۰ نویسه است");

            RuleFor(x => x.ShopName)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("نام فروشگاه"));

            RuleFor(x => x.NationalCode)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("کد ملی"))
                .ValidNationalId();
        }
    }
}
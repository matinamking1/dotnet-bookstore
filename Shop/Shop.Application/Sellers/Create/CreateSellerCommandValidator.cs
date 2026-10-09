using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Sellers.Create
{
    public class CreateSellerCommandValidator : AbstractValidator<CreateSellerCommand>
    {
        public CreateSellerCommandValidator()
        {
            RuleFor(x => x.ShopName)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("نام فروشگاه"));

            RuleFor(x => x.NationalCode)
                .NotEmpty()
                .WithMessage(ValidationMessages.required("کد ملی"))
                .ValidNationalId();
        }
    }
}
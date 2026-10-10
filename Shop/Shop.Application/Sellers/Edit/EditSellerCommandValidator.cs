using Common.Application.Validation;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Sellers.Edit
{
    public class EditSellerCommandValidator : AbstractValidator<EditSellerCommand>
    {
        public EditSellerCommandValidator()
        {
            RuleFor(x => x.ShopName)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("نام فروشگاه"));

            RuleFor(x => x.NationalCode)
                .NotEmpty()
                .WithMessage(ValidationMessages.required("کد ملی"))
                .ValidNationalId();

            RuleFor(x => x.SellerStatus)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("وضعیت"));
        }
    }
}
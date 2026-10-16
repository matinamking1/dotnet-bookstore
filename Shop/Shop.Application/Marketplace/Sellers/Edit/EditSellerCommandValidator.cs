using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Marketplace.Sellers.Edit
{
    public class EditSellerCommandValidator : AbstractValidator<EditSellerCommand>
    {
        public EditSellerCommandValidator()
        {
            RuleFor(x => x.SellerId).GreaterThan(0);
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.ShopName).MaximumLength(200);

            RuleFor(x => x.ShopName)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("نام فروشگاه"));

            RuleFor(x => x.NationalCode)
                .NotEmpty()
                .WithMessage(ValidationMessages.RequiredField("کد ملی"))
                .ValidNationalId();

            RuleFor(x => x.SellerStatus)
                .IsInEnum()
                .WithMessage(ValidationMessages.RequiredField("وضعیت"));
        }
    }
}
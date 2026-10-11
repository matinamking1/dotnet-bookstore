using Common.Application.Validation;
using FluentValidation;

namespace Shop.Application.Users.ChargeWallet
{
    public class ChargeWalletUserCommandValidator : AbstractValidator<ChargeWalletUserCommand>
    {
        public ChargeWalletUserCommandValidator()
        {
            RuleFor(x => x.Description)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("توضیحات"));

            RuleFor(x => x.Price)
                .NotEmpty()
                .NotNull()
                .GreaterThanOrEqualTo(1000)
                .WithMessage("حداقل 1000 تومان باید شارژ شود");
        }
    }
}
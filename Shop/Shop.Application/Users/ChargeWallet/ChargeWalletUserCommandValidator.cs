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
                .GreaterThanOrEqualTo(Shop.Domain.Customers.Wallets.WalletAccount.MinimumDeposit)
                .WithMessage("حداقل شارژ هزار تومان، معادل ده هزار ریال است");
        }
    }
}

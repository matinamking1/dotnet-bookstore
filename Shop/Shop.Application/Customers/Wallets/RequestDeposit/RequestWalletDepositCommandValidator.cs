using Common.Application.Validation;
using FluentValidation;
using Shop.Domain.Customers.Wallets.Enums;

namespace Shop.Application.Customers.Wallets.RequestDeposit
{
    public class RequestWalletDepositCommandValidator : AbstractValidator<RequestWalletDepositCommand>
    {
        public RequestWalletDepositCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Price).PrecisionScale(18, 2, true);
            RuleFor(x => x.Description).MaximumLength(500);
            RuleFor(x => x.WalletType).IsInEnum();
            RuleFor(x => x.IsFinally).Equal(false);
            RuleFor(x => x.WalletType).Equal(WalletType.Deposit);

            RuleFor(x => x.Description)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.RequiredField("توضیحات"));

            RuleFor(x => x.Price)
                .NotEmpty()
                .NotNull()
                .GreaterThanOrEqualTo(Shop.Domain.Customers.Wallets.WalletAccount.MinimumDeposit)
                .WithMessage("حداقل شارژ هزار تومان، معادل ده هزار ریال است");
        }
    }
}
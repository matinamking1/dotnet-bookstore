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
            RuleFor(x => x.Description).Must(description => description == null || description.Trim().Length <= 500)
                .WithMessage("حداکثر طول توضیحات ۵۰۰ نویسه است");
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
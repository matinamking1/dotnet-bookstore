using FluentValidation;

namespace Shop.Application.Sales.Orders.ConfirmPayment
{
    public class ConfirmOrderPaymentCommandValidator : AbstractValidator<ConfirmOrderPaymentCommand>
    {
        public ConfirmOrderPaymentCommandValidator()
        {
            RuleFor(x => x.OrderId).GreaterThan(0);
            RuleFor(x => x.PaymentReference).NotEmpty().MaximumLength(150);
        }
    }
}
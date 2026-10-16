using FluentValidation;

namespace Shop.Application.Sales.Orders.Payments
{
    public class ConfirmOrderPaymentCommandInputValidator : AbstractValidator<ConfirmOrderPaymentCommand>
    {
        public ConfirmOrderPaymentCommandInputValidator()
        {
            RuleFor(x => x.OrderId).GreaterThan(0);
            RuleFor(x => x.PaymentReference).NotEmpty().MaximumLength(150);
        }
    }
}

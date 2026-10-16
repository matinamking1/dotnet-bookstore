using FluentValidation;

namespace Shop.Application.Sales.Orders.Cancel
{
    public class CancelOrderCommandInputValidator : AbstractValidator<CancelOrderCommand>
    {
        public CancelOrderCommandInputValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.OrderId).GreaterThan(0);
        }
    }
}

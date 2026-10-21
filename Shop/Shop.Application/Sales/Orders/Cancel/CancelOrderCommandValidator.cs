using FluentValidation;

namespace Shop.Application.Sales.Orders.Cancel
{
    public class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
    {
        public CancelOrderCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.OrderId).GreaterThan(0);
        }
    }
}

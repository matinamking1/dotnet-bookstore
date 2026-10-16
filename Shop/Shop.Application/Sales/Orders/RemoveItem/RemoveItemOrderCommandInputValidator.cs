using FluentValidation;

namespace Shop.Application.Sales.Orders.RemoveItem
{
    public class RemoveItemOrderCommandInputValidator : AbstractValidator<RemoveItemOrderCommand>
    {
        public RemoveItemOrderCommandInputValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.OrderItemId).GreaterThan(0);
        }
    }
}

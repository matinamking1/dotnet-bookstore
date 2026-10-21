using FluentValidation;

namespace Shop.Application.Sales.Orders.RemoveItem
{
    public class RemoveOrderItemCommandValidator : AbstractValidator<RemoveOrderItemCommand>
    {
        public RemoveOrderItemCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.OrderItemId).GreaterThan(0);
        }
    }
}
using FluentValidation;

namespace Shop.Application.Sales.Orders.Shipping
{
    public class DeliverOrderCommandInputValidator : AbstractValidator<DeliverOrderCommand>
    {
        public DeliverOrderCommandInputValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.OrderId).GreaterThan(0);
            RuleFor(x => x.SellerId).GreaterThan(0);
        }
    }
}

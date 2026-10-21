using FluentValidation;

namespace Shop.Application.Sales.Orders.Deliver
{
    public class DeliverOrderCommandValidator : AbstractValidator<DeliverOrderCommand>
    {
        public DeliverOrderCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.OrderId).GreaterThan(0);
            RuleFor(x => x.SellerId).GreaterThan(0);
        }
    }
}
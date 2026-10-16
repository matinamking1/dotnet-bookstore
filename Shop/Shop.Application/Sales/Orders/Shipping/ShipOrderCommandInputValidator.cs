using FluentValidation;

namespace Shop.Application.Sales.Orders.Shipping
{
    public class ShipOrderCommandInputValidator : AbstractValidator<ShipOrderCommand>
    {
        public ShipOrderCommandInputValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.OrderId).GreaterThan(0);
            RuleFor(x => x.SellerId).GreaterThan(0);
            RuleFor(x => x.TrackingCode).NotEmpty().MaximumLength(100);
        }
    }
}

using FluentValidation;

namespace Shop.Application.Sales.Orders.Ship
{
    public class ShipOrderCommandValidator : AbstractValidator<ShipOrderCommand>
    {
        public ShipOrderCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.OrderId).GreaterThan(0);
            RuleFor(x => x.SellerId).GreaterThan(0);
            RuleFor(x => x.TrackingCode).NotEmpty().Must(value => value == null || value.Trim().Length <= 100)
                .WithMessage("حداکثر طول کد رهگیری ۱۰۰ نویسه است");
        }
    }
}
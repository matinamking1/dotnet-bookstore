using FluentValidation;

namespace Shop.Application.Sales.Orders.Expire
{
    public class ExpireOrderReservationCommandValidator : AbstractValidator<ExpireOrderReservationCommand>
    {
        public ExpireOrderReservationCommandValidator()
        {
            RuleFor(x => x.OrderId).GreaterThan(0);
        }
    }
}
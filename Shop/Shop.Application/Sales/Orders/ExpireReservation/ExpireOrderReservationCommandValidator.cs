using FluentValidation;

namespace Shop.Application.Sales.Orders.ExpireReservation
{
    public class ExpireOrderReservationCommandValidator : AbstractValidator<ExpireOrderReservationCommand>
    {
        public ExpireOrderReservationCommandValidator()
        {
            RuleFor(x => x.OrderId).GreaterThan(0);
        }
    }
}
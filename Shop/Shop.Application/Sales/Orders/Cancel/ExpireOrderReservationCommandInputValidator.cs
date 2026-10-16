using FluentValidation;

namespace Shop.Application.Sales.Orders.Cancel
{
    public class ExpireOrderReservationCommandInputValidator : AbstractValidator<ExpireOrderReservationCommand>
    {
        public ExpireOrderReservationCommandInputValidator()
        {
            RuleFor(x => x.OrderId).GreaterThan(0);
        }
    }
}

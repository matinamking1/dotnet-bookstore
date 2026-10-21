using Common.Application;

namespace Shop.Application.Sales.Orders.Expire
{
    public record ExpireOrderReservationCommand : IBaseCommand
    {
        public long OrderId { get; private set; }

        public ExpireOrderReservationCommand(long orderId)
        {
            OrderId = orderId;
        }
    }
}
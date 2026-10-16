using Common.Application;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Orders.Cancel
{
    public record CancelOrderCommand(long UserId, long OrderId) : IBaseCommand;
    public record ExpireOrderReservationCommand(long OrderId) : IBaseCommand;

    public class CancelOrderCommandHandler : IBaseCommandHandler<CancelOrderCommand>,
        IBaseCommandHandler<ExpireOrderReservationCommand>
    {
        private readonly IOrderRepository _orders;
        private readonly IListingRepository _listings;
        private readonly TimeProvider _time;
        public CancelOrderCommandHandler(IOrderRepository orders, IListingRepository listings, TimeProvider time)
        { _orders = orders; _listings = listings; _time = time; }

        public async Task<OperationResult> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orders.GetTracking(request.OrderId);
            if (order == null || order.UserId != request.UserId) return OperationResult.NotFound();
            return await Cancel(order);
        }

        // Dispatch from a trusted background process, not a public customer endpoint.
        public async Task<OperationResult> Handle(ExpireOrderReservationCommand request, CancellationToken cancellationToken)
        {
            var order = await _orders.GetTracking(request.OrderId);
            if (order == null) return OperationResult.NotFound();
            if (order.Status != OrderStatus.AwaitingPayment || order.ReservationExpiresAt > _time.GetUtcNow().UtcDateTime)
                return OperationResult.Success();
            return await Cancel(order);
        }

        private async Task<OperationResult> Cancel(Shop.Domain.Sales.Orders.Order order)
        {
            order.Cancel();
            foreach (var item in order.OrderItems)
            {
                var listing = await _listings.GetTracking(item.ListingId);
                listing?.Release(order.Id);
            }
            await _orders.Save();
            return OperationResult.Success();
        }
    }
}

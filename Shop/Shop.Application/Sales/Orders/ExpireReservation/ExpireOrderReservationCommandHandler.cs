using Common.Application;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.ExpireReservation
{
    public class ExpireOrderReservationCommandHandler : IBaseCommandHandler<ExpireOrderReservationCommand>
    {
        private readonly IOrderRepository _orders;
        private readonly IListingRepository _listings;
        private readonly TimeProvider _time;

        public ExpireOrderReservationCommandHandler(IOrderRepository orders, IListingRepository listings,
            TimeProvider time)
        {
            _orders = orders;
            _listings = listings;
            _time = time;
        }

        public async Task<OperationResult> Handle(ExpireOrderReservationCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var order = await _orders.GetTracking(request.OrderId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (order == null) return OperationResult.NotFound();
            if (order.Status != OrderStatus.AwaitingPayment || order.ReservationExpiresAt == null ||
                order.ReservationExpiresAt > _time.GetUtcNow().UtcDateTime)
                return OperationResult.Success();
            return await Cancel(order, cancellationToken);
        }

        private async Task<OperationResult> Cancel(Domain.Sales.Orders.Order order,
            CancellationToken cancellationToken)
        {
            if (order.Status == OrderStatus.Rejected) return OperationResult.Success();
            var listings = new List<Listing>();
            foreach (var item in order.OrderItems)
            {
                var listing = await _listings.GetTracking(item.ListingId, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                if (listing != null) listings.Add(listing);
            }

            cancellationToken.ThrowIfCancellationRequested();
            order.Cancel();
            foreach (var listing in listings) listing.Release(order.Id);
            cancellationToken.ThrowIfCancellationRequested();
            await _orders.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}
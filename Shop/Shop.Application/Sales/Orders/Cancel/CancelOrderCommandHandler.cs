using Common.Application;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Sales.Orders.Enums;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.Cancel
{
    public class CancelOrderCommandHandler : IBaseCommandHandler<CancelOrderCommand>
    {
        private readonly IOrderRepository _orders;
        private readonly IListingRepository _listings;
        private readonly TimeProvider _time;

        public CancelOrderCommandHandler(IOrderRepository orders, IListingRepository listings, TimeProvider time)
        {
            _orders = orders;
            _listings = listings;
            _time = time;
        }

        public async Task<OperationResult> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var order = await _orders.GetTracking(request.OrderId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (order == null || order.UserId != request.UserId) return OperationResult.NotFound();
            return await Cancel(order, cancellationToken);
        }


        private async Task<OperationResult> Cancel(Shop.Domain.Sales.Orders.Order order,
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
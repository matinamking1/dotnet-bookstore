using Common.Application;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.Ship
{
    public class ShipOrderCommandHandler : IBaseCommandHandler<ShipOrderCommand>
    {
        private readonly IOrderRepository _orders;
        private readonly ISellerRepository _sellers;

        public ShipOrderCommandHandler(IOrderRepository orders, ISellerRepository sellers)
        {
            _orders = orders;
            _sellers = sellers;
        }

        public async Task<OperationResult> Handle(ShipOrderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var order = await _orders.GetTracking(request.OrderId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            var seller = await _sellers.GetAsync(request.SellerId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (order == null || seller == null || seller.UserId != request.UserId) return OperationResult.NotFound();
            order.Ship(request.SellerId, request.TrackingCode);
            cancellationToken.ThrowIfCancellationRequested();
            await _orders.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}
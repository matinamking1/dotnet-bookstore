using Common.Application;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.Shipping
{
    public record ShipOrderCommand(long UserId, long OrderId, long SellerId, string TrackingCode) : IBaseCommand;
    public record DeliverOrderCommand(long UserId, long OrderId, long SellerId) : IBaseCommand;

    public class ShipOrderCommandHandler : IBaseCommandHandler<ShipOrderCommand>, IBaseCommandHandler<DeliverOrderCommand>
    {
        private readonly IOrderRepository _orders;
        private readonly ISellerRepository _sellers;
        public ShipOrderCommandHandler(IOrderRepository orders, ISellerRepository sellers)
        { _orders = orders; _sellers = sellers; }

        public async Task<OperationResult> Handle(ShipOrderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var order = await _orders.GetTracking(request.OrderId, cancellationToken);
            var seller = await _sellers.GetAsync(request.SellerId, cancellationToken);
            if (order == null || seller == null || seller.UserId != request.UserId) return OperationResult.NotFound();
            order.Ship(request.SellerId, request.TrackingCode);
            cancellationToken.ThrowIfCancellationRequested();
            await _orders.Save(cancellationToken);
            return OperationResult.Success();
        }

        public async Task<OperationResult> Handle(DeliverOrderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var order = await _orders.GetTracking(request.OrderId, cancellationToken);
            if (order == null || order.UserId != request.UserId) return OperationResult.NotFound();
            order.Deliver(request.SellerId);
            cancellationToken.ThrowIfCancellationRequested();
            await _orders.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}

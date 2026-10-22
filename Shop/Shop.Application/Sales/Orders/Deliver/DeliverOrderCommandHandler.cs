using Common.Application;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.Deliver
{
    public class DeliverOrderCommandHandler : IBaseCommandHandler<DeliverOrderCommand>
    {
        private readonly IOrderRepository _orders;

        public DeliverOrderCommandHandler(IOrderRepository orders, ISellerRepository sellers)
        {
            _orders = orders;
        }

        public async Task<OperationResult> Handle(DeliverOrderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var order = await _orders.GetTracking(request.OrderId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (order == null || order.UserId != request.UserId) return OperationResult.NotFound();
            order.Deliver(request.SellerId);
            cancellationToken.ThrowIfCancellationRequested();
            await _orders.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}
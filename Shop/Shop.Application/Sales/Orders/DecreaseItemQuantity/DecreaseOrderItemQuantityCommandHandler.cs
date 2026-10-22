using Common.Application;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.DecreaseItemQuantity
{
    public class DecreaseOrderItemQuantityCommandHandler : IBaseCommandHandler<DecreaseOrderItemQuantityCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public DecreaseOrderItemQuantityCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OperationResult> Handle(DecreaseOrderItemQuantityCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var currentOrder = await _orderRepository.CurrentOrderBy(request.UserId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            if (currentOrder == null)
            {
                return OperationResult.NotFound();
            }

            currentOrder.DecreaseCountItem(request.ItemId, request.Count);

            cancellationToken.ThrowIfCancellationRequested();

            await _orderRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
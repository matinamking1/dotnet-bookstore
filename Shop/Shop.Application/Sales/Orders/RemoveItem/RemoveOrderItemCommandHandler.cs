using Common.Application;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.RemoveItem
{
    public class RemoveOrderItemCommandHandler : IBaseCommandHandler<RemoveOrderItemCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public RemoveOrderItemCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OperationResult> Handle(RemoveOrderItemCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var currentOrder = await _orderRepository.CurrentOrderBy(request.UserId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            if (currentOrder == null)
            {
                return OperationResult.NotFound();
            }

            currentOrder.RemoveItem(request.OrderItemId);

            cancellationToken.ThrowIfCancellationRequested();

            await _orderRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
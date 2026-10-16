using Common.Application;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.RemoveItem
{
    public class RemoveItemOrderCommandHandler : IBaseCommandHandler<RemoveItemOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public RemoveItemOrderCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OperationResult> Handle(RemoveItemOrderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var currentOrder = await _orderRepository.CurrentOrderBy(request.UserId);

            if (currentOrder == null)
            {
                return OperationResult.NotFound();
            }

            currentOrder.RemoveItem(request.OrderItemId);

            cancellationToken.ThrowIfCancellationRequested();

            await _orderRepository.Save();

            return OperationResult.Success();
        }
    }
}
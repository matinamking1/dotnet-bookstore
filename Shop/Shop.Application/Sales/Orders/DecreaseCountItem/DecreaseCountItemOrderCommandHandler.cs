using Common.Application;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.DecreaseCountItem
{
    public class DecreaseCountItemOrderCommandHandler : IBaseCommandHandler<DecreaseCountItemOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public DecreaseCountItemOrderCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OperationResult> Handle(DecreaseCountItemOrderCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var currentOrder = await _orderRepository.CurrentOrderBy(request.UserId, cancellationToken);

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
using Common.Application;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Orders.IncreaseCountItem
{
    public class IncreaseCountItemOrderCommandHandler : IBaseCommandHandler<IncreaseCountItemOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public IncreaseCountItemOrderCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OperationResult> Handle(IncreaseCountItemOrderCommand request,
            CancellationToken cancellationToken)
        {
            var currentOrder = await _orderRepository.CurrentOrderBy(request.UserId);

            if (currentOrder == null)
            {
                return OperationResult.NotFound();
            }

            currentOrder.IncreaseCountItem(request.ItemId, request.Count);

            await _orderRepository.Save();

            return OperationResult.Success();
        }
    }
}
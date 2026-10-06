using Common.Application;
using Shop.Domain.OrderAgg.Repository;

namespace Shop.Application.Orders.ChangeCountItem
{
    public class ChangeCountItemCommandHandler : IBaseCommandHandler<ChangeCountItemCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public ChangeCountItemCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OperationResult> Handle(ChangeCountItemCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetTracking(request.Id);

            if (order == null)
            {
                return OperationResult.NotFound();
            }

            order.ChangeCountItem(request.OrderItemId, request.Count);

            await _orderRepository.Save();

            return OperationResult.Success();
        }
    }
}
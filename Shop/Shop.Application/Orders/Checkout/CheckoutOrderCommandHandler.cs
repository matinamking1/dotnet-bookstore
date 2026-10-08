using Common.Application;
using Shop.Domain.OrderAgg.Repository;

namespace Shop.Application.Orders.Checkout
{
    public class CheckoutOrderCommandHandler : IBaseCommandHandler<CheckoutOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public CheckoutOrderCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OperationResult> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.CurrentOrderBy(request.UserId);

            if (order == null)
            {
                return OperationResult.NotFound();
            }

            order.Checkout(request.UserGeneralInformationId);

            return OperationResult.Success();
        }
    }
}
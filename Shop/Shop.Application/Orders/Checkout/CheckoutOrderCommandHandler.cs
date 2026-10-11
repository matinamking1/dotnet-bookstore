using Common.Application;
using Shop.Domain.OrderAgg;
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
            var order = await _orderRepository.CurrentOrderBy(request.OrderId);

            if (order == null)
            {
                return OperationResult.NotFound();
            }

            var orderAddress = new OrderAddress(request.CityId, request.PostalCode, request.PostalAddress,
                request.PhoneNumber, request.Name, request.Family, request.NationalCode);

            order.Checkout(orderAddress);

            return OperationResult.Success();
        }
    }
}
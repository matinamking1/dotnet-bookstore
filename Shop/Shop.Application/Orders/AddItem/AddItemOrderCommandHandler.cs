using AngleSharp.Io;
using Common.Application;
using Shop.Domain.OrderAgg;
using Shop.Domain.OrderAgg.Repository;
using Shop.Domain.SellerAgg.Repository;

namespace Shop.Application.Orders.AddItem
{
    public class AddItemOrderCommandHandler : IBaseCommandHandler<AddItemOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ISellerRepository _sellerRepository;

        public AddItemOrderCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OperationResult> Handle(AddItemOrderCommand request, CancellationToken cancellationToken)
        {
            var inventory = await _sellerRepository.GetInventoryBy(request.InventoryId);

            if (inventory == null)
            {
                return OperationResult.NotFound("همچین چیزی وجود نداره");
            }

            if (inventory.Count < request.Count)
            {
                return OperationResult.Error("تعداد بیشتر از موجودیست");
            }

            var order = await _orderRepository.CurrentOrderBy(request.UserId);

            if (order == null)
            {
                order = new Order(request.UserId);
            }

            order.AddItem(new OrderItem(order.Id, request.InventoryId, inventory.Price, request.Count));

            if (ItemCountBiggerThanInventoryCount(request.InventoryId, order, inventory))
            {
                return OperationResult.Error("تعداد بیشتر از موجودیست");
            }

            await _orderRepository.Save();

            return OperationResult.Success();
        }

        private bool ItemCountBiggerThanInventoryCount(long inventoryId, Order order, InventoryResult inventory)
        {
            var orderItem = order.OrderItems.First(x => x.InventoryId == inventoryId);

            if (inventory.Count < orderItem.Count)
            {
                return true;
            }

            return false;
        }
    }
}
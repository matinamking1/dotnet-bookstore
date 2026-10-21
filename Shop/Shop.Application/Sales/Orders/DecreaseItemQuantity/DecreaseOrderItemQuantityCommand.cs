using Common.Application;

namespace Shop.Application.Sales.Orders.DecreaseItemQuantity
{
    public record DecreaseOrderItemQuantityCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long ItemId { get; private set; }
        public int Count { get; private set; }

        public DecreaseOrderItemQuantityCommand(long userId, long itemId, int count)
        {
            UserId = userId;
            ItemId = itemId;
            Count = count;
        }
    }
}
using Common.Application;

namespace Shop.Application.Sales.Orders.IncreaseItemQuantity
{
    public record IncreaseOrderItemQuantityCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long ItemId { get; private set; }
        public int Count { get; private set; }

        public IncreaseOrderItemQuantityCommand(long userId, long itemId, int count)
        {
            UserId = userId;
            ItemId = itemId;
            Count = count;
        }
    }
}
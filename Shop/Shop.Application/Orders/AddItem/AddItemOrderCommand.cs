using Common.Application;

namespace Shop.Application.Orders.AddItem
{
    public record AddItemOrderCommand : IBaseCommand
    {
        public long InventoryId { get; private set; }
        public int Count { get; private set; }
        public long UserId { get; set; }
    }
}
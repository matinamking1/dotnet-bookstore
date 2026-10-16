using Common.Application;
namespace Shop.Application.Orders.AddItem
{
    public record AddItemOrderCommand(long UserId, long InventoryId, int Count) : IBaseCommand;
}

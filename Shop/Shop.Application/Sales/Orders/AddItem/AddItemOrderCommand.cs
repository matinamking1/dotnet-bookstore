using Common.Application;
namespace Shop.Application.Sales.Orders.AddItem
{
    public record AddItemOrderCommand(long UserId, long InventoryId, int Count) : IBaseCommand;
}

using Common.Application;

namespace Shop.Application.Sales.Orders.DecreaseCountItem
{
    public record DecreaseCountItemOrderCommand : IBaseCommand
    {
        public long UserId { get; set; }
        public long ItemId { get; set; }
        public int Count { get; set; }
    }
}
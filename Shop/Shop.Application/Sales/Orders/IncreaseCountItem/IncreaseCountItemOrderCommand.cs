using Common.Application;

namespace Shop.Application.Sales.Orders.IncreaseCountItem
{
    public record IncreaseCountItemOrderCommand : IBaseCommand
    {
        public long UserId { get; set; }
        public long ItemId { get; set; }
        public int Count { get; set; }
    }
}
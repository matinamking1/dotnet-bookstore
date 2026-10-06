using Common.Application;

namespace Shop.Application.Orders.ChangeCountItem
{
    public record ChangeCountItemCommand : IBaseCommand
    {
        public long Id { get; set; }
        public long OrderItemId { get; set; }
        public int Count { get; set; }
    }
}
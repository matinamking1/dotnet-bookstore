using Common.Application;

namespace Shop.Application.Orders.RemoveItem
{
    public record RemoveItemOrderCommand : IBaseCommand
    {
        public long UserId { get; set; }
        public long OrderItemId { get; set; }
    }
}
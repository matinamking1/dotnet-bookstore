using Common.Application;

namespace Shop.Application.Orders.Checkout
{
    public record CheckoutOrderCommand : IBaseCommand
    {
        public long UserId { get; set; }
        public long UserGeneralInformationId { get; set; }
    }
}
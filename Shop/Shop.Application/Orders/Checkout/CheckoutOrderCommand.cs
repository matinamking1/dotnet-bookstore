using Common.Application;

namespace Shop.Application.Orders.Checkout
{
    public class CheckoutOrderCommand : IBaseCommand
    {
        public long UserId { get; set; }
        public long UserGeneralInformationId { get; set; }
    }
}
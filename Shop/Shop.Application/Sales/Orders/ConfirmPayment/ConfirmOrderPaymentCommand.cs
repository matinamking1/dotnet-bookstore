using Common.Application;

namespace Shop.Application.Sales.Orders.ConfirmPayment
{
    public record ConfirmOrderPaymentCommand : IBaseCommand
    {
        public long OrderId { get; private set; }
        public string PaymentReference { get; private set; }

        public ConfirmOrderPaymentCommand(long orderId, string paymentReference)
        {
            OrderId = orderId;
            PaymentReference = paymentReference;
        }
    }
}
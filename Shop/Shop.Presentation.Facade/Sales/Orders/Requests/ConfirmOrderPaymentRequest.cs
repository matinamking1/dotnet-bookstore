
namespace Shop.Presentation.Facade.Sales.Orders.Requests
{
    public sealed record ConfirmOrderPaymentRequest(string PaymentReference)
    {
        public override string ToString() => "ConfirmOrderPaymentRequest { [redacted] }";
    }
}

namespace Shop.Application.Sales.Orders.ConfirmPayment.Services
{
    public interface IOrderPaymentVerifier
    {
        public Task<VerifiedOrderPayment?> Verify(long orderId, string reference, CancellationToken cancellationToken);
    }
}
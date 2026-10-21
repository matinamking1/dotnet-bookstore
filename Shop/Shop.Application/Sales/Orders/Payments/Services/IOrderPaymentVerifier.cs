namespace Shop.Application.Sales.Orders.Payments.Services
{
    public interface IOrderPaymentVerifier
    {
        public Task<VerifiedOrderPayment?> Verify(long orderId, string reference, CancellationToken cancellationToken);
    }
}
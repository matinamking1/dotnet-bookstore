using Shop.Application.Sales.Orders.ConfirmPayment.Services;

namespace Shop.Api.Shared
{
    internal sealed class UnconfiguredPaymentVerifier : IOrderPaymentVerifier
    {
        public Task<VerifiedOrderPayment?> Verify(long orderId, string reference, CancellationToken cancellationToken) =>
            throw new UnconfiguredPaymentException();
    }
}

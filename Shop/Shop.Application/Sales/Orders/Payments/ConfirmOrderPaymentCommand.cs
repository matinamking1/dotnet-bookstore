using Common.Application;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Sales.Orders.Repository;

namespace Shop.Application.Sales.Orders.Payments
{
    public record ConfirmOrderPaymentCommand(long OrderId, string PaymentReference) : IBaseCommand;
    public record VerifiedOrderPayment(long OrderId, string Reference, decimal Amount, string Currency);

    // A host must provide a gateway adapter that verifies reference, amount and merchant/order binding.
    public interface IOrderPaymentVerifier
    {
        Task<VerifiedOrderPayment?> Verify(long orderId, string reference, CancellationToken cancellationToken);
    }

    public class ConfirmOrderPaymentCommandHandler : IBaseCommandHandler<ConfirmOrderPaymentCommand>
    {
        private readonly IOrderRepository _orders;
        private readonly IListingRepository _listings;
        private readonly IOrderPaymentVerifier _verifier;
        private readonly TimeProvider _time;
        public ConfirmOrderPaymentCommandHandler(IOrderRepository orders, IListingRepository listings,
            IOrderPaymentVerifier verifier, TimeProvider time)
        { _orders = orders; _listings = listings; _verifier = verifier; _time = time; }

        public async Task<OperationResult> Handle(ConfirmOrderPaymentCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var payment = await _verifier.Verify(request.OrderId, request.PaymentReference, cancellationToken);
            if (payment == null || payment.OrderId != request.OrderId || payment.Reference != request.PaymentReference || payment.Currency != "IRR")
                return OperationResult.Error("پرداخت توسط درگاه تأیید نشد");
            var order = await _orders.GetTracking(request.OrderId, cancellationToken);
            if (order == null) return OperationResult.NotFound();
            if (order.HasPayment(payment.Reference, payment.Amount)) return OperationResult.Success();
            var now = _time.GetUtcNow().UtcDateTime;
            var listings = new List<Listing>();
            foreach (var item in order.OrderItems.OrderBy(x => x.ListingId))
            {
                var listing = await _listings.GetTracking(item.ListingId, cancellationToken);
                var reservation = listing?.Reservations.FirstOrDefault(x => x.OrderId == order.Id);
                if (listing == null || reservation == null || reservation.ExpiresAt <= now ||
                    reservation.Quantity != item.Count || listing.Count < item.Count)
                    return OperationResult.Error("رزرو معتبر سفارش وجود ندارد");
                listings.Add(listing);
            }
            cancellationToken.ThrowIfCancellationRequested();
            order.ConfirmPayment(payment.Reference, payment.Amount, now);
            foreach (var listing in listings) listing.CommitReservation(order.Id, now);
            cancellationToken.ThrowIfCancellationRequested();
            await _orders.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}

using Common.Application;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.Repository;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Sales.Orders.Policies;

namespace Shop.Application.Sales.Orders.Checkout
{
    public class CheckoutOrderCommandHandler : IBaseCommandHandler<CheckoutOrderCommand>
    {
        private readonly IOrderRepository _orders;
        private readonly IListingRepository _listings;
        private readonly ISellerRepository _sellers;
        private readonly CheckoutPolicy _policy;
        private readonly TimeProvider _time;

        public CheckoutOrderCommandHandler(IOrderRepository orders, IListingRepository listings,
            ISellerRepository sellers, CheckoutPolicy policy, TimeProvider time)
        {
            _orders = orders;
            _listings = listings;
            _sellers = sellers;
            _policy = policy;
            _time = time;
        }

        public async Task<OperationResult> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var order = await _orders.GetTracking(request.OrderId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (order == null || order.UserId != request.UserId) return OperationResult.NotFound();
            var address = new OrderAddress(new AddressDetails(request.CityId, request.PostalCode, request.PostalAddress,
                request.PhoneNumber, request.Name, request.Family, request.NationalCode));
            var now = _time.GetUtcNow().UtcDateTime;
            var expires = now + _policy.ReservationDuration;
            var purchases =
                new List<(Listing Listing, OrderItem Item, Shop.Domain.Marketplace.Sellers.Seller Seller)>();
            foreach (var item in order.OrderItems.OrderBy(x => x.ListingId))
            {
                var listing = await _listings.GetTracking(item.ListingId, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                if (listing == null) return OperationResult.Error("عرضه وجود ندارد");
                var seller = await _sellers.GetTracking(listing.SellerId, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                if (seller?.SellerStatus != SellerStatus.Accepted || !listing.IsActive ||
                    listing.SalePrice != item.Price || listing.BookEditionId != item.Book.BookEditionId ||
                    listing.Condition != item.Book.Condition ||
                    listing.ConditionDescription != item.Book.ConditionDescription ||
                    listing.AvailableCount(now) < item.Count)
                    return OperationResult.Error("قیمت، وضعیت عرضه یا موجودی تغییر کرده است؛ سبد را به‌روز کنید");
                purchases.Add((listing, item, seller));
            }

            cancellationToken.ThrowIfCancellationRequested();
            order.Checkout(address, _policy.PerSellerShipping, now, expires);
            foreach (var purchase in purchases)
            {
                purchase.Seller.ParticipateInSale();
                purchase.Listing.Reserve(order.Id, purchase.Item.Count, now, expires);
            }

            // Repositories share the scoped ShopContext: one SaveChanges transaction writes order + all reservations.
            cancellationToken.ThrowIfCancellationRequested();
            await _orders.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}
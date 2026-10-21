using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Enums;
using Common.Application;
using Shop.Domain.Sales.Orders.Repository;
using Shop.Domain.Marketplace.Listings.Repository;

namespace Shop.Application.Sales.Orders.IncreaseItemQuantity
{
    public class IncreaseOrderItemQuantityCommandHandler : IBaseCommandHandler<IncreaseOrderItemQuantityCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IListingRepository _listings;
        private readonly ISellerRepository _sellers;
        private readonly TimeProvider _time;

        public IncreaseOrderItemQuantityCommandHandler(IOrderRepository orderRepository, IListingRepository listings,
            ISellerRepository sellers, TimeProvider time)
        {
            _orderRepository = orderRepository;
            _listings = listings;
            _sellers = sellers;
            _time = time;
        }

        public async Task<OperationResult> Handle(IncreaseOrderItemQuantityCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var currentOrder = await _orderRepository.CurrentOrderBy(request.UserId, cancellationToken);

            if (currentOrder == null)
            {
                return OperationResult.NotFound();
            }

            var item = currentOrder.OrderItems.FirstOrDefault(x => x.Id == request.ItemId);
            if (item == null) return OperationResult.NotFound();
            var listing = await _listings.GetAsync(item.ListingId, cancellationToken);
            if (listing == null) return OperationResult.NotFound();
            var seller = await _sellers.GetAsync(listing.SellerId, cancellationToken);
            if (!listing.IsActive || seller?.SellerStatus != SellerStatus.Accepted || listing.SalePrice != item.Price ||
                listing.Condition != item.Book.Condition ||
                listing.ConditionDescription != item.Book.ConditionDescription ||
                (long)item.Count + request.Count > listing.AvailableCount(_time.GetUtcNow().UtcDateTime))
                return OperationResult.Error("قیمت، وضعیت عرضه یا موجودی تغییر کرده است");
            cancellationToken.ThrowIfCancellationRequested();
            currentOrder.IncreaseCountItem(request.ItemId, request.Count);

            cancellationToken.ThrowIfCancellationRequested();

            await _orderRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
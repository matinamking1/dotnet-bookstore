using Common.Application;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Repository;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;

namespace Shop.Application.Marketplace.Listings.Create
{
    public class CreateListingCommandHandler : IBaseCommandHandler<CreateListingCommand>
    {
        private readonly ISellerRepository _sellers;
        private readonly IListingRepository _listings;
        private readonly IBookEditionRepository _editions;

        public CreateListingCommandHandler(ISellerRepository sellers, IListingRepository listings,
            IBookEditionRepository editions)
        {
            _sellers = sellers;
            _listings = listings;
            _editions = editions;
        }

        public async Task<OperationResult> Handle(CreateListingCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var seller = await _sellers.GetTracking(request.SellerId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (seller == null) return OperationResult.NotFound();
            var edition = await _editions.GetAsync(request.BookEditionId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (edition == null) return OperationResult.NotFound();
            if (seller.SellerStatus != SellerStatus.Accepted) return OperationResult.Error("فروشنده تأیید نشده است");
            var listing = new Listing(request.SellerId, request.BookEditionId, request.Count, request.Price,
                request.DiscountPercentage, request.Condition, request.ConditionDescription, request.ActualImageName);
            listing.Activate(seller.SellerStatus == SellerStatus.Accepted);
            seller.ParticipateInSale();
            await _listings.AddAsync(listing, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            await _listings.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}
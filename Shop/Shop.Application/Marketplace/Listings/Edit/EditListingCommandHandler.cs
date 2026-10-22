using Common.Application;
using Shop.Domain.Marketplace.Listings.Repository;

namespace Shop.Application.Marketplace.Listings.Edit
{
    public class EditListingCommandHandler : IBaseCommandHandler<EditListingCommand>
    {
        private readonly IListingRepository _listings;
        private readonly TimeProvider _time;

        public EditListingCommandHandler(IListingRepository listings, TimeProvider time)
        {
            _listings = listings;
            _time = time;
        }

        public async Task<OperationResult> Handle(EditListingCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var listing = await _listings.GetTracking(request.ListingId, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (listing == null || listing.SellerId != request.SellerId) return OperationResult.NotFound();
            listing.Edit(request.Count, request.Price, request.DiscountPercentage, request.Condition,
                request.ConditionDescription, request.ActualImageName, _time.GetUtcNow().UtcDateTime);
            cancellationToken.ThrowIfCancellationRequested();
            await _listings.Save(cancellationToken);
            return OperationResult.Success();
        }
    }
}
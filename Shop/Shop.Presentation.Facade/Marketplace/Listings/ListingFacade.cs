using Common.Application.Files;
using Shop.Application.Shared.Files;
using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Marketplace.Listings.Create;
using Shop.Application.Marketplace.Listings.Edit;
using Shop.Presentation.Facade.Files;
using Shop.Presentation.Facade.Marketplace.Listings.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Catalog.Books.Index.Search.DTOs;
using Shop.Query.Marketplace.Listings.Books.Index;
using Shop.Query.Marketplace.Listings.Sellers.Index;
using Shop.Query.Marketplace.Listings.Sellers.Index.DTOs;
using Shop.Query.Marketplace.Listings.Show;

namespace Shop.Presentation.Facade.Marketplace.Listings
{
    internal sealed class ListingFacade : IListingFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        private readonly IFileOwnershipStore _ownership;
        private readonly IFileStorage _files;
        private readonly IFileContentValidator _content;
        public ListingFacade(ISender sender, ICurrentActor actor, IFileOwnershipStore ownership, IFileStorage files, IFileContentValidator content)
        {
            _sender = sender;
            _actor = actor;
            _ownership = ownership;
            _files = files;
            _content = content;
        }

        public async Task<OperationResult> CreateListingAsync(CreateListingRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireSellerId();
            ArgumentNullException.ThrowIfNull(request);
            if (!string.IsNullOrWhiteSpace(request.ActualImageName) &&
                !await _ownership.IsOwnedAsync(_actor.RequireUserId(), StorageAreas.ListingImages, request.ActualImageName, cancellationToken))
                return OperationResult.Error("The image is not owned by this account.");
            return await _sender.Send(new CreateListingCommand(_actor.RequireSellerId(), request.BookEditionId, request.Price, request.Count, request.DiscountPercentage, request.Condition, request.ConditionDescription, request.ActualImageName), cancellationToken);
        }

        public async Task<OperationResult> EditListingAsync(long listingId, EditListingRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireSellerId();
            ArgumentNullException.ThrowIfNull(request);
            if (!string.IsNullOrWhiteSpace(request.ActualImageName) &&
                !await _ownership.IsOwnedAsync(_actor.RequireUserId(), StorageAreas.ListingImages, request.ActualImageName, cancellationToken))
                return OperationResult.Error("The image is not owned by this account.");
            return await _sender.Send(new EditListingCommand(_actor.RequireSellerId(), listingId, request.Price, request.Count, request.DiscountPercentage, request.Condition, request.ConditionDescription, request.ActualImageName), cancellationToken);
        }

        public async Task<BookOfferDto?> GetListingByIdAsync(long listingId, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetListingByIdQuery(listingId), cancellationToken);
        }

        public async Task<PagedResult<BookOfferDto>> GetBookOffersAsync(long bookId, int page, int take, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetBookOffersQuery(bookId, page, take), cancellationToken);
        }

        public async Task<PagedResult<SellerListingDto>> GetSellerListingsAsync(int page, int take, CancellationToken cancellationToken)
        {
            _actor.RequireSellerId();
            return await _sender.Send(new GetSellerListingsQuery(_actor.RequireSellerId(), page, take), cancellationToken);
        }

        public async Task<string> UploadImageAsync(UploadListingImageRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireSellerId();
            string? fileName = null;
            await ImageUploadOperation.ExecuteImageAsync(_files, _content, new FormFileAdapter(request.File),
                StorageAreas.ListingImages, async name =>
                {
                    await _ownership.RecordAsync(_actor.RequireUserId(), StorageAreas.ListingImages, name, cancellationToken);
                    fileName = name;
                }, null, cancellationToken);
            return fileName ?? throw new InvalidOperationException("Upload did not produce a file name.");
        }
    }
}

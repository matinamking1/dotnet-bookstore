using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Marketplace.Listings.Requests;
using Shop.Query.Catalog.Books.Index.Search.DTOs;
using Shop.Query.Marketplace.Listings.Sellers.Index.DTOs;

namespace Shop.Presentation.Facade.Marketplace.Listings
{
    public interface IListingFacade
    {
        Task<string> UploadImageAsync(UploadListingImageRequest request, CancellationToken cancellationToken);
        Task<OperationResult> CreateListingAsync(CreateListingRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditListingAsync(long listingId, EditListingRequest request, CancellationToken cancellationToken);
        Task<BookOfferDto?> GetListingByIdAsync(long listingId, CancellationToken cancellationToken);
        Task<PagedResult<BookOfferDto>> GetBookOffersAsync(long bookId, int page, int take, CancellationToken cancellationToken);
        Task<PagedResult<SellerListingDto>> GetSellerListingsAsync(int page, int take, CancellationToken cancellationToken);
    }
}

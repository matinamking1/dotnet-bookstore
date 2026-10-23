using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Customers.Wishlists.Requests;
using Shop.Query.Customers.Wishlists.Index.DTOs;
using Shop.Query.Customers.Wishlists.Matches.Index.DTOs;

namespace Shop.Presentation.Facade.Customers.Wishlists
{
    public interface IWishlistFacade
    {
        Task<OperationResult<long>> AddWishlistItemAsync(AddWishlistItemRequest request, CancellationToken cancellationToken);
        Task<OperationResult> RemoveWishlistItemAsync(long itemId, CancellationToken cancellationToken);
        Task<PagedResult<WishlistItemDto>> GetWishlistAsync(int page, int take, CancellationToken cancellationToken);
        Task<PagedResult<WishlistMatchDto>> GetWishlistMatchesAsync(int page, int take, CancellationToken cancellationToken);
    }
}

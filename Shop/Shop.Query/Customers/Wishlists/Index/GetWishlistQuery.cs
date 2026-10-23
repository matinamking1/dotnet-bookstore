using Shop.Query.Customers.Wishlists.Index.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Customers.Wishlists.Index
{
    public sealed record GetWishlistQuery(long UserId, int Page = 1, int Take = 20)
        : IQuery<PagedResult<WishlistItemDto>>;
}
using Common.Query.Pagination;
using Shop.Query.Customers.Wishlists.Matches.Index.DTOs;
using Common.Query;

namespace Shop.Query.Customers.Wishlists.Matches.Index
{
    public record GetWishlistMatchesQuery(long UserId, int Page = 1, int Take = 20)
        : IQuery<PagedResult<WishlistMatchDto>>;
}
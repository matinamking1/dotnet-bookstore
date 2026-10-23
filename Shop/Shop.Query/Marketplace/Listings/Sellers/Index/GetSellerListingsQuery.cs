using Shop.Query.Marketplace.Listings.Sellers.Index.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Marketplace.Listings.Sellers.Index
{
    public sealed record GetSellerListingsQuery(long SellerId, int Page = 1, int Take = 20)
        : IQuery<PagedResult<SellerListingDto>>;
}
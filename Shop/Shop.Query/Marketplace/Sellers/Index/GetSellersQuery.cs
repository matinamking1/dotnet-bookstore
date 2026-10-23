using Shop.Query.Marketplace.Sellers.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Marketplace.Sellers.Index
{
    public sealed record GetSellersQuery(int Page = 1, int Take = 20) : IQuery<PagedResult<SellerSummaryDto>>;
}
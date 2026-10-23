using Shop.Query.Marketplace.Sellers.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Marketplace.Sellers.Show
{
    public sealed record GetSellerByIdQuery(long SellerId) : IQuery<SellerSummaryDto?>;
}
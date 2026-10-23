using Shop.Query.Marketplace.Sellers.Profile.Show.DTOs;
using Common.Query;

namespace Shop.Query.Marketplace.Sellers.Profile.Show
{
    public sealed record GetSellerProfileQuery(long SellerId) : IQuery<SellerProfileDto?>;
}
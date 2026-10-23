using Shop.Query.Content.Banners.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Content.Banners.Index
{
    public sealed record GetBannersQuery(
        int Page = 1,
        int Take = 20,
        Shop.Domain.Content.Enums.BannerPosition? Position = null) : IQuery<PagedResult<BannerDto>>;
}
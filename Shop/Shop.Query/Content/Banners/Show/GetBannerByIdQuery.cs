using Shop.Query.Content.Banners.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Content.Banners.Show
{
    public sealed record GetBannerByIdQuery(long Id) : IQuery<BannerDto?>;
}
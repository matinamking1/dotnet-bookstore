using Microsoft.AspNetCore.Http;
using Shop.Domain.Content.Enums;

namespace Shop.Presentation.Facade.Content.Banners.Requests
{
    public sealed record CreateBannerRequest(string Link, IFormFile ImageName, BannerPosition BannerPosition)
    {
        public override string ToString() => "CreateBannerRequest { [redacted] }";
    }
}

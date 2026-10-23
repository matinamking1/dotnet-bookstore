using Microsoft.AspNetCore.Http;
using Shop.Domain.Content.Enums;

namespace Shop.Presentation.Facade.Content.Banners.Requests
{
    public sealed record EditBannerRequest(string Link, IFormFile? ImageName, BannerPosition BannerPosition)
    {
        public override string ToString() => "EditBannerRequest { [redacted] }";
    }
}

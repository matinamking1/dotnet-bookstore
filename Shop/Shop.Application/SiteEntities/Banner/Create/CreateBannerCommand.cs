using Common.Application;
using Microsoft.AspNetCore.Http;
using Shop.Domain.SiteEntity.Enums;

namespace Shop.Application.SiteEntities.Banner.Create
{
    public record CreateBannerCommand : IBaseCommand
    {
        public string Link { get; private set; }
        public IFormFile ImageName { get; private set; }
        public BannerPosition BannerPosition { get; private set; }

        public CreateBannerCommand(string link, IFormFile imageName, BannerPosition bannerPosition)
        {
            Link = link;
            ImageName = imageName;
            BannerPosition = bannerPosition;
        }
    }
}
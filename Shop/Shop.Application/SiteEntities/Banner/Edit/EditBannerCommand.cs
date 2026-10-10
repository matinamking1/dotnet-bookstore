using Common.Application;
using Microsoft.AspNetCore.Http;
using Shop.Domain.SiteEntity.Enums;

namespace Shop.Application.SiteEntities.Banner.Edit
{
    public record EditBannerCommand : IBaseCommand
    {
        public long BannerId { get; private set; }
        public string Link { get; private set; }
        public IFormFile ImageName { get; private set; }
        public BannerPosition BannerPosition { get; private set; }

        public EditBannerCommand(long bannerId, string link, IFormFile imageName, BannerPosition bannerPosition)
        {
            BannerId = bannerId;
            Link = link;
            ImageName = imageName;
            BannerPosition = bannerPosition;
        }
    }
}
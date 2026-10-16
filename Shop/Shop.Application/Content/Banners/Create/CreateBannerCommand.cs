using Common.Application;
using Common.Application.Files;
using Shop.Domain.Content.Enums;

namespace Shop.Application.Content.Banners.Create
{
    public record CreateBannerCommand : IBaseCommand
    {
        public string Link { get; private set; }
        public IUploadedFile ImageName { get; private set; }
        public BannerPosition BannerPosition { get; private set; }

        public CreateBannerCommand(string link, IUploadedFile imageName, BannerPosition bannerPosition)
        {
            Link = link;
            ImageName = imageName;
            BannerPosition = bannerPosition;
        }
    }
}
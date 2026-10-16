using Common.Application;
using Common.Application.Files;
using Shop.Domain.Content.Enums;

namespace Shop.Application.Content.Banners.Edit
{
    public record EditBannerCommand : IBaseCommand
    {
        public long BannerId { get; private set; }
        public string Link { get; private set; }
        public IUploadedFile? ImageName { get; private set; }
        public BannerPosition BannerPosition { get; private set; }

        public EditBannerCommand(long bannerId, string link, IUploadedFile? imageName, BannerPosition bannerPosition)
        {
            BannerId = bannerId;
            Link = link;
            ImageName = imageName;
            BannerPosition = bannerPosition;
        }
    }
}
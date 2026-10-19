using Common.Domain;
using Shop.Domain.Content.Enums;

namespace Shop.Domain.Content
{
    public sealed class Banner : AggregateRoot
    {
        public string Link { get; private set; } = string.Empty;
        public string ImageName { get; private set; } = string.Empty;
        public BannerPosition BannerPosition { get; private set; }

        private Banner()
        {
        }

        public Banner(string link, string imageName, BannerPosition bannerPosition) =>
            Edit(link, imageName, bannerPosition);

        public void Edit(string link, string imageName, BannerPosition bannerPosition)
        {
            var validLink = DomainGuard.Text(link, nameof(Link), 500);
            var validImage = DomainGuard.Text(imageName, nameof(ImageName), 120);
            DomainGuard.EnumValue(bannerPosition);
            Link = validLink;
            ImageName = validImage;
            BannerPosition = bannerPosition;
        }
    }
}
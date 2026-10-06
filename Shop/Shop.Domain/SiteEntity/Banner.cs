using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.SiteEntity.Enums;

namespace Shop.Domain.SiteEntity
{
    public class Banner : BaseEntity
    {
        private string _link;

        public string Link
        {
            get => _link;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Link));
                _link = value;
            }
        }

        private string _imageName;

        public string ImageName
        {
            get => _imageName;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(ImageName));
                _imageName = value;
            }
        }

        public BannerPosition BannerPosition { get; private set; }

        public Banner(string link, string imageName, BannerPosition bannerPosition)
        {
            Link = link;
            ImageName = imageName;
            BannerPosition = bannerPosition;
        }

        public void Edit(string link, string imageName, BannerPosition bannerPosition)
        {
            Link = link;
            ImageName = imageName;
            BannerPosition = bannerPosition;
        }
    }
}
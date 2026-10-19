using Shop.Domain.Content;
using Shop.Domain.Content.Enums;

namespace Test.Domain.Domain.Content.Builder
{
    internal sealed class BannerBuilder
    {
        private string _link = "/books";
        private string _imageName = "banner.jpg";
        private BannerPosition _bannerPosition = BannerPosition.زیر_اسلایدر;

        public BannerBuilder SetLink(string link)
        {
            _link = link;
            return this;
        }

        public BannerBuilder SetImageName(string imageName)
        {
            _imageName = imageName;
            return this;
        }

        public BannerBuilder SetBannerPosition(BannerPosition bannerPosition)
        {
            _bannerPosition = bannerPosition;
            return this;
        }

        public Banner Build()
        {
            return new Banner(_link, _imageName, _bannerPosition);
        }
    }
}
using Shop.Domain.Content;

namespace Test.Domain.Domain.Content.Builder
{
    internal sealed class SliderBuilder
    {
        private string _title = "Test Slider";
        private string _link = "/books";
        private string _imageName = "slider.jpg";

        public SliderBuilder SetTitle(string title)
        {
            _title = title;
            return this;
        }

        public SliderBuilder SetLink(string link)
        {
            _link = link;
            return this;
        }

        public SliderBuilder SetImageName(string imageName)
        {
            _imageName = imageName;
            return this;
        }

        public Slider Build()
        {
            return new Slider(_title, _link, _imageName);
        }
    }
}
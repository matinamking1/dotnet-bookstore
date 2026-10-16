using Common.Domain.Exceptions;
using Shop.Domain.Content;
using Shop.Domain.Content.Enums;

namespace Test.Domain.Domain.Content
{
    public class ContentRulesTests
    {
        [Fact]
        public void Banner_rejects_invalid_edits_atomically()
        {
            var position = Enum.GetValues<BannerPosition>()[0];
            var banner = new Banner("/books", "banner.jpg", position);
            Assert.Throws<InvalidDomainException>(() => banner.Edit("/changed", "", position));
            Assert.Throws<InvalidDomainException>(() => banner.Edit("/changed", "other.jpg", (BannerPosition)int.MaxValue));
            Assert.Equal("/books", banner.Link);
            Assert.Equal("banner.jpg", banner.ImageName);
            Assert.Equal(position, banner.BannerPosition);
            banner.Edit("/new", "new.jpg", position);
            Assert.Equal("/new", banner.Link);
        }

        [Fact]
        public void Slider_validates_lengths_before_changing_state()
        {
            var slider = new Slider("Title", "/books", "slider.jpg");
            Assert.Throws<InvalidDomainException>(() => slider.Edit("Changed", new string('x', 501), "other.jpg"));
            Assert.Throws<InvalidDomainException>(() => slider.Edit("Changed", "/new", new string('x', 121)));
            Assert.Equal("Title", slider.Title);
            Assert.Equal("/books", slider.Link);
            slider.Edit("New title", "/new", "new.jpg");
            Assert.Equal("New title", slider.Title);
        }
    }
}

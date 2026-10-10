using Common.Application;
using Microsoft.AspNetCore.Http;

namespace Shop.Application.SiteEntities.Slider.Edit
{
    public record EditSliderCommand : IBaseCommand
    {
        public long SliderId { get; private set; }
        public string Title { get; private set; }
        public string Link { get; private set; }
        public IFormFile ImageName { get; private set; }

        public EditSliderCommand(string title, string link, IFormFile imageName, long sliderId)
        {
            Title = title;
            Link = link;
            ImageName = imageName;
            SliderId = sliderId;
        }
    }
}
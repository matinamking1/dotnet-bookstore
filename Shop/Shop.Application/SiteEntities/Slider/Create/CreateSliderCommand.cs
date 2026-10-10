using Common.Application;
using Microsoft.AspNetCore.Http;

namespace Shop.Application.SiteEntities.Slider.Create
{
    public record CreateSliderCommand : IBaseCommand
    {
        public string Title { get; private set; }
        public string Link { get; private set; }
        public IFormFile ImageName { get; private set; }

        public CreateSliderCommand(string title, string link, IFormFile imageName)
        {
            Title = title;
            Link = link;
            ImageName = imageName;
        }
    }
}
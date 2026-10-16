using Common.Application;
using Common.Application.Files;

namespace Shop.Application.Content.Sliders.Edit
{
    public record EditSliderCommand : IBaseCommand
    {
        public long SliderId { get; private set; }
        public string Title { get; private set; }
        public string Link { get; private set; }
        public IUploadedFile? ImageName { get; private set; }

        public EditSliderCommand(string title, string link, IUploadedFile? imageName, long sliderId)
        {
            Title = title;
            Link = link;
            ImageName = imageName;
            SliderId = sliderId;
        }
    }
}
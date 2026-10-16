using Common.Application;
using Common.Application.Files;

namespace Shop.Application.Content.Sliders.Create
{
    public record CreateSliderCommand : IBaseCommand
    {
        public string Title { get; private set; }
        public string Link { get; private set; }
        public IUploadedFile ImageName { get; private set; }

        public CreateSliderCommand(string title, string link, IUploadedFile imageName)
        {
            Title = title;
            Link = link;
            ImageName = imageName;
        }
    }
}
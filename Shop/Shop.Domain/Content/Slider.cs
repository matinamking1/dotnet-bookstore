using Common.Domain;

namespace Shop.Domain.Content
{
    public sealed class Slider : AggregateRoot
    {
        public string Title { get; private set; } = string.Empty;
        public string Link { get; private set; } = string.Empty;
        public string ImageName { get; private set; } = string.Empty;

        private Slider()
        {
        }

        public Slider(string title, string link, string imageName) => Edit(title, link, imageName);

        public void Edit(string title, string link, string imageName)
        {
            var validTitle = DomainGuard.Text(title, nameof(Title), 120);
            var validLink = DomainGuard.Text(link, nameof(Link), 500);
            var validImage = DomainGuard.Text(imageName, nameof(ImageName), 120);
            Title = validTitle;
            Link = validLink;
            ImageName = validImage;
        }
    }
}
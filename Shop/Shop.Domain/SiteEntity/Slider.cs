using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.SiteEntity
{
    public class Slider : BaseEntity
    {
        private string _title;

        public string Title
        {
            get => _title;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Title));

                _title = value;
            }
        }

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

        public Slider(string title, string link, string imageName)
        {
            Title = title;
            Link = link;
            ImageName = imageName;
        }

        public void Edit(string title, string link, string imageName)
        {
            Title = title;
            Link = link;
            ImageName = imageName;
        }
    }
}
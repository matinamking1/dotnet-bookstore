using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.Catalog.Books
{
    public class BookImage : BaseEntity
    {
        public long BookId { get; internal set; }
        private string _imageName = string.Empty;

        public string ImageName
        {
            get => _imageName;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(ImageName));
                _imageName = value;
            }
        }

        public int Sequence { get; private set; }

        public BookImage(string imageName, int sequence)
        {
            ImageName = DomainGuard.Text(imageName, nameof(ImageName), 100);
            if (sequence < 0) throw new InvalidDomainException("ترتیب تصویر نامعتبر است");
            Sequence = sequence;
        }
    }
}
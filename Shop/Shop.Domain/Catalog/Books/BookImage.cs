using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.Catalog.Books
{
    public sealed class BookImage : BaseEntity
    {
        public long BookId { get; internal set; }
        public string ImageName { get; private set; }
        public int Sequence { get; private set; }

        public BookImage(string imageName, int sequence)
        {
            ImageName = DomainGuard.Text(imageName, nameof(ImageName), 100);

            if (sequence < 0) throw new InvalidDomainException("ترتیب تصویر نامعتبر است");

            Sequence = sequence;
        }
    }
}
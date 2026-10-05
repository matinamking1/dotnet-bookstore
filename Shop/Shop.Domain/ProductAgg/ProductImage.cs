using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.ProductAgg
{
    public class ProductImage : BaseEntity
    {
        public long ProductId { get; internal set; }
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

        public int Sequence { get; private set; }

        public ProductImage(string imageName, int sequence)
        {
            ImageName = imageName;
            Sequence = sequence;
        }
    }
}
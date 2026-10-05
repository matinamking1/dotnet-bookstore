using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.ProductAgg
{
    public class ProductSpecification : BaseEntity
    {
        public long ProductId { get; internal set; }
        private string _key;

        public string Key
        {
            get => _key;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Key));

                _key = value;
            }
        }

        private string _value;

        public string Value
        {
            get => _value;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Value));

                _value = value;
            }
        }

        public ProductSpecification(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
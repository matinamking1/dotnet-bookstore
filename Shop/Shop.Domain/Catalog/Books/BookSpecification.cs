using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.Catalog.Books
{
    public class BookSpecification : BaseEntity
    {
        public long BookId { get; internal set; }
        private string _key = string.Empty;

        public string Key
        {
            get => _key;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Key));

                _key = value;
            }
        }

        private string _value = string.Empty;

        public string Value
        {
            get => _value;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Value));

                _value = value;
            }
        }

        public BookSpecification(string key, string value)
        {
            Key = DomainGuard.Text(key, nameof(Key), 50);
            Value = DomainGuard.Text(value, nameof(Value), 100);
        }
    }
}
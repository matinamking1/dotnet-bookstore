using Common.Domain;

namespace Shop.Domain.Catalog.Books
{
    public sealed class BookSpecification : BaseEntity
    {
        public long BookId { get; internal set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public BookSpecification(string key, string value)
        {
            Key = DomainGuard.Text(key, nameof(Key), 50);
            Value = DomainGuard.Text(value, nameof(Value), 100);
        }
    }
}

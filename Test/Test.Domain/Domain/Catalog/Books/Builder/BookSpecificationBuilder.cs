using Shop.Domain.Catalog.Books;

namespace Test.Domain.Domain.Catalog.Books.Builder
{
    internal sealed class BookSpecificationBuilder
    {
        private string _key = "Language";
        private string _value = "Persian";

        public BookSpecificationBuilder SetKey(string key)
        {
            _key = key;
            return this;
        }

        public BookSpecificationBuilder SetValue(string value)
        {
            _value = value;
            return this;
        }

        public BookSpecification Build()
        {
            return new BookSpecification(_key, _value);
        }
    }
}
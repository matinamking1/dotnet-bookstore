using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Shared.Builder.ValueObject
{
    internal sealed class SlugBuilder
    {
        private string _value = "test-slug";

        public SlugBuilder SetValue(string value)
        {
            _value = value;
            return this;
        }

        public Slug Build()
        {
            return new Slug(_value);
        }

        public Slug BuildFromStoredValue()
        {
            return Slug.FromStoredValue(_value);
        }
    }
}
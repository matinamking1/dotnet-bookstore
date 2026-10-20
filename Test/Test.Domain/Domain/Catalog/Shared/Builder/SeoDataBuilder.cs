using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Test.Domain.Domain.Catalog.Shared.Builder
{
    internal sealed class SeoDataBuilder
    {
        private string _metaTitle = "Test title";
        private string _metaDescription = "Test description";
        private string _metaKeyWords = "books";
        private bool _indexPage = true;
        private string _canonical = "/catalog/test";
        private string _schema = "{}";

        public SeoDataBuilder SetMetaTitle(string metaTitle)
        {
            _metaTitle = metaTitle;
            return this;
        }

        public SeoDataBuilder SetMetaDescription(string metaDescription)
        {
            _metaDescription = metaDescription;
            return this;
        }

        public SeoDataBuilder SetMetaKeyWords(string metaKeyWords)
        {
            _metaKeyWords = metaKeyWords;
            return this;
        }

        public SeoDataBuilder SetIndexPage(bool indexPage)
        {
            _indexPage = indexPage;
            return this;
        }

        public SeoDataBuilder SetCanonical(string canonical)
        {
            _canonical = canonical;
            return this;
        }

        public SeoDataBuilder SetSchema(string schema)
        {
            _schema = schema;
            return this;
        }

        public SeoData Build()
        {
            return new SeoData(_metaTitle, _metaDescription, _metaKeyWords, _indexPage, _canonical, _schema);
        }
    }
}
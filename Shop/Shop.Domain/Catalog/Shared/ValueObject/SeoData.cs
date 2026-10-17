using Common.Domain.Exceptions;

namespace Shop.Domain.Catalog.Shared
{
    public sealed record SeoData
    {
        public string MetaTitle { get; private set; } = string.Empty;
        public string MetaDescription { get; private set; } = string.Empty;
        public string MetaKeyWords { get; private set; } = string.Empty;
        public bool IndexPage { get; private set; }
        public string Canonical { get; private set; } = string.Empty;
        public string Schema { get; private set; } = string.Empty;

        private SeoData()
        {
        }

        public SeoData(string metaTitle, string metaDescription, string metaKeyWords, bool indexPage, string canonical,
            string schema)
        {
            MetaTitle = DomainGuard.Text(metaTitle, nameof(MetaTitle), 500);
            MetaDescription = DomainGuard.Text(metaDescription, nameof(MetaDescription), 500);
            MetaKeyWords = DomainGuard.Text(metaKeyWords, nameof(MetaKeyWords), 500);
            IndexPage = indexPage;
            Canonical = DomainGuard.Text(canonical, nameof(Canonical), 2000);
            Schema = DomainGuard.Text(schema, nameof(Schema), 20000);
        }

        public void EnsureValidForCategory()
        {
            DomainGuard.Text(Canonical, nameof(Canonical), 500);
        }

        public static SeoData CreateEmpty()
        {
            return new SeoData();
        }
    }
}
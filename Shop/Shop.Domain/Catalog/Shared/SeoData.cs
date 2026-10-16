namespace Shop.Domain.Catalog.Shared
{
    public record SeoData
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
            MetaTitle = metaTitle;
            MetaDescription = metaDescription;
            MetaKeyWords = metaKeyWords;
            IndexPage = indexPage;
            Canonical = canonical;
            Schema = schema;
        }

        public static SeoData CreateEmpty()
        {
            return new SeoData();
        }
    }
}
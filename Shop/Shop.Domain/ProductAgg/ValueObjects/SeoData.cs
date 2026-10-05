namespace Shop.Domain.ProductAgg.ValueObjects
{
    public record SeoData
    {
        public string MetaTitle { get; private set; }
        public string MetaDescription { get; private set; }
        public string MetaKeyWords { get; private set; }
        public bool IndexPage { get; private set; }
        public string Canonical { get; private set; }
        public string Schima { get; private set; }

        private SeoData()
        {
        }

        public SeoData(string metaTitle, string metaDescription, string metaKeyWords, bool indexPage, string canonical,
            string schima)
        {
            MetaTitle = metaTitle;
            MetaDescription = metaDescription;
            MetaKeyWords = metaKeyWords;
            IndexPage = indexPage;
            Canonical = canonical;
            Schima = schima;
        }

        public static SeoData CreateEmpty()
        {
            return new SeoData();
        }
    }
}
using Common.Domain.Exceptions;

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
            MetaTitle = ValidateText(metaTitle, nameof(MetaTitle), 500);
            MetaDescription = ValidateText(metaDescription, nameof(MetaDescription), 500);
            MetaKeyWords = ValidateText(metaKeyWords, nameof(MetaKeyWords), 500);
            IndexPage = indexPage;
            Canonical = ValidateText(canonical, nameof(Canonical), 2000);
            Schema = ValidateText(schema, nameof(Schema), 20000);
        }

        public void EnsureValidForCategory()
        {
            ValidateText(Canonical, nameof(Canonical), 500);
        }

        private static string ValidateText(string? value, string name, int maximumLength)
        {
            if (value == null || value.Length > maximumLength)
                throw new InvalidDomainException($"{name} از محدودیت مجاز SEO خارج است");
            return value; // Empty metadata is valid; do not truncate or rewrite URLs.
        }

        public static SeoData CreateEmpty()
        {
            return new SeoData();
        }
    }
}
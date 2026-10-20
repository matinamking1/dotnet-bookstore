using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Shop.Query.Shared
{
    public sealed class SeoDataDto
    {
        public string MetaTitle { get; set; } = string.Empty;
        public string MetaDescription { get; set; } = string.Empty;
        public string MetaKeyWords { get; set; } = string.Empty;
        public bool IndexPage { get; set; }
        public string Canonical { get; set; } = string.Empty;
        public string Schema { get; set; } = string.Empty;
        internal static SeoDataDto From(SeoData value) => new()
        {
            MetaTitle = value.MetaTitle, MetaDescription = value.MetaDescription, MetaKeyWords = value.MetaKeyWords,
            IndexPage = value.IndexPage, Canonical = value.Canonical, Schema = value.Schema
        };
    }
}

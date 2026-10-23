using Shop.Domain.Catalog.Shared.ValueObject;

namespace Shop.Presentation.Facade.Shared
{
    public sealed record SeoRequest(string MetaTitle, string MetaDescription, string MetaKeyWords,
        bool IndexPage, string Canonical, string Schema)
    {
        internal SeoData ToDomain() => new(MetaTitle, MetaDescription, MetaKeyWords, IndexPage, Canonical, Schema);
    }
}

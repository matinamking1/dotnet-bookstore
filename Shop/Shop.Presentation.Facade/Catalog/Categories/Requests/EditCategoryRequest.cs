using Shop.Presentation.Facade.Shared;

namespace Shop.Presentation.Facade.Catalog.Categories.Requests
{
    public sealed record EditCategoryRequest(string Title, string? Slug, SeoRequest? SeoData)
    {
        public override string ToString() => "EditCategoryRequest { [redacted] }";
    }
}

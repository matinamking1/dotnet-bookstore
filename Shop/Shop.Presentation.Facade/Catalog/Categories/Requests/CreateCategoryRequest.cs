using Shop.Presentation.Facade.Shared;

namespace Shop.Presentation.Facade.Catalog.Categories.Requests
{
    public sealed record CreateCategoryRequest(string Title, string Slug, SeoRequest? SeoData)
    {
        public override string ToString() => "CreateCategoryRequest { [redacted] }";
    }
}

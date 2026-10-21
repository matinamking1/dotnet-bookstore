using Common.Application;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Shop.Application.Catalog.Categories.CreateChild
{
    public record CreateChildCategoryCommand : IBaseCommand
    {
        public long Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string? Slug { get; private set; }
        public SeoData? SeoData { get; private set; }

        public CreateChildCategoryCommand(long id, string title, string? slug, SeoData? seoData)
        {
            Id = id;
            Title = title;
            Slug = slug;
            SeoData = seoData;
        }
    }
}
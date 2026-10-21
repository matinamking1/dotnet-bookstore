using Common.Application;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Shop.Application.Catalog.Categories.Create
{
    public record CreateCategoryCommand : IBaseCommand
    {
        public string Title { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;
        public SeoData? SeoData { get; private set; }

        public CreateCategoryCommand(string title, string slug, SeoData? seoData)
        {
            Title = title;
            Slug = slug;
            SeoData = seoData;
        }
    }
}
using Common.Application;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Shop.Application.Catalog.Categories.Create
{
    public record CreateCategoryCommand : IBaseCommand
    {
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public SeoData? SeoData { get; set; }
    }
}
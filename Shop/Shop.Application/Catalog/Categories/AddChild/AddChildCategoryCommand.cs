using Common.Application;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Shop.Application.Catalog.Categories.AddChild
{
    public record AddChildCategoryCommand : IBaseCommand
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public SeoData? SeoData { get; set; }
    }
}
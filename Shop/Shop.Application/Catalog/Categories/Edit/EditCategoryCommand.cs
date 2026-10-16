using Common.Application;
using Shop.Domain.Catalog.Shared;

namespace Shop.Application.Catalog.Categories.Edit
{
    public record EditCategoryCommand : IBaseCommand
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public SeoData? SeoData { get; set; }
    }
}
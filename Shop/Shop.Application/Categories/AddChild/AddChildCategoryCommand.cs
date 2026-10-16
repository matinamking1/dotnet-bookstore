using Common.Application;
using Shop.Domain.Catalog.Shared;

namespace Shop.Application.Categories.AddChild
{
    public record AddChildCategoryCommand : IBaseCommand
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string? Slug { get; set; }
        public SeoData SeoData { get; set; }
    }
}
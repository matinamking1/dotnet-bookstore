using Common.Application;
using Common.Domain.ValueObjects;

namespace Shop.Application.Categories.Create
{
    public record CreateCategoryCommand : IBaseCommand
    {
        public string Title { get; set; }
        public string Slug { get; set; }
        public SeoData SeoData { get; set; }
    }
}
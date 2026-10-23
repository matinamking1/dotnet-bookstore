using Common.Query.Dtos;
using Shop.Query.Shared;

namespace Shop.Query.Catalog.Categories.Shared.DTOs
{
    public class CategoryDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public SeoDataDto SeoData { get; set; } = new();
        public List<ChildCategoryDto> ChildCategory { get; set; } = new();
    }
}
using Common.Query.Dtos;
using Shop.Query.Shared;
using Common.Query;

namespace Shop.Query.Categories.DTOs
{
    public class ChildCategoryDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public SeoDataDto SeoData { get; set; } = new();
        public long? ParentId { get; set; }
        public List<SecondaryChildCategoryDto> SecondaryChildCategory { get; set; } = new();
    }
}
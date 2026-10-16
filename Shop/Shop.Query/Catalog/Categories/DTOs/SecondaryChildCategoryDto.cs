using Shop.Query.Shared;
using Common.Query;

namespace Shop.Query.Categories.DTOs
{
    public class SecondaryChildCategoryDto : AbstractDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public SeoDataDto SeoData { get; set; } = new();
        public long? ParentId { get; set; }
    }
}
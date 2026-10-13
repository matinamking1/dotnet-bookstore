using Common.Domain.ValueObjects;
using Common.Query;

namespace Shop.Query.Categories.DTOs
{
    public class CategoryDto : AbstractBaseDto
    {
        public string Title { get; set; }
        public string? Slug { get; set; }
        public SeoData SeoData { get; set; }
        public List<ChildCategoryDto> ChildCategory { get; set; }
    }
}
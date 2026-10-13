using System.Globalization;
using Shop.Domain.CategoryAgg;
using Shop.Query.Categories.DTOs;

namespace Shop.Query.Categories
{
    public static class CategoryMapper
    {
        public static CategoryDto Map(this Category? category)
        {
            if (category == null)
            {
                return null;
            }

            return new CategoryDto
            {
                Id = category.Id,
                Title = category.Title,
                Slug = category.Slug,
                SeoData = category.SeoData,
                ChildCategory = category.Childes.MapChildCategory(),
                CreatedAt = category.CreatedAt.ToString(CultureInfo.InvariantCulture)
            };
        }

        public static ChildCategoryDto MapChild(this Category category)
        {
            return new ChildCategoryDto
            {
                Id = category.Id,
                Title = category.Title,
                Slug = category.Slug,
                SeoData = category.SeoData,
                ParentId = category.ParentId,
                SecondaryChildCategory = category.Childes.MapSecondaryChildCategory(),
                CreatedAt = category.CreatedAt.ToString(CultureInfo.InvariantCulture)
            };
        }

        private static List<ChildCategoryDto> MapChildCategory(this IReadOnlyList<Category> categories)
        {
            var childCategory = new List<ChildCategoryDto>();

            foreach (var category in categories)
            {
                childCategory.Add(new ChildCategoryDto
                {
                    Id = category.Id,
                    Title = category.Title,
                    Slug = category.Slug,
                    SeoData = category.SeoData,
                    ParentId = category.ParentId,
                    SecondaryChildCategory = category.Childes.MapSecondaryChildCategory(),
                    CreatedAt = category.CreatedAt.ToString(CultureInfo.InvariantCulture)
                });
            }

            return childCategory;
        }

        private static List<SecondaryChildCategoryDto> MapSecondaryChildCategory(
            this IReadOnlyList<Category> categories)
        {
            var childCategory = new List<SecondaryChildCategoryDto>();

            foreach (var category in categories)
            {
                childCategory.Add(new SecondaryChildCategoryDto
                {
                    Id = category.Id,
                    Title = category.Title,
                    Slug = category.Slug,
                    SeoData = category.SeoData,
                    ParentId = category.ParentId,
                    CreatedAt = category.CreatedAt.ToString(CultureInfo.InvariantCulture)
                });
            }

            return childCategory;
        }
    }
}
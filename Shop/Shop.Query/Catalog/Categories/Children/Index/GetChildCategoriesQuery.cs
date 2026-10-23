using Shop.Query.Catalog.Categories.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Catalog.Categories.Children.Index
{
    public record GetChildCategoriesQuery : IQuery<List<ChildCategoryDto>>
    {
        public int Page { get; set; } = 1;
        public int Take { get; set; } = 100;
        public long ParentId { get; set; }
    }
}
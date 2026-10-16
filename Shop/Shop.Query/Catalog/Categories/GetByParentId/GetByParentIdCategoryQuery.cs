using Common.Query;
using Shop.Query.Categories.DTOs;

namespace Shop.Query.Categories.GetByParentId
{
    public record GetByParentIdCategoryQuery : IQuery<List<ChildCategoryDto>>
    {
        public int Page { get; set; } = 1;
        public int Take { get; set; } = 100;
        public long ParentId { get; set; }
    }
}
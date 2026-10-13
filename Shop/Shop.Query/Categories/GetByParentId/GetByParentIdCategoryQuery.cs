using Common.Query;
using Shop.Query.Categories.DTOs;

namespace Shop.Query.Categories.GetByParentId
{
    public record GetByParentIdCategoryQuery : IQuery<List<ChildCategoryDto>>
    {
        public long ParentId { get; set; }
    }
}
using Shop.Query.Catalog.Categories.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Catalog.Categories.Show
{
    public record GetCategoryByIdQuery : IQuery<CategoryDto?>
    {
        public long CategoryId { get; set; }
    }
}
using Shop.Query.Catalog.Categories.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Catalog.Categories.Index
{
    public record GetCategoriesQuery(int Page = 1, int Take = 100) : IQuery<List<CategoryDto>>;
}
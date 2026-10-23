using Shop.Query.Catalog.Editions.Shared.DTOs;
using Common.Query;
using Common.Query.Pagination;

namespace Shop.Query.Catalog.Editions.Index
{
    public sealed record GetBookEditionsQuery(long BookId, int Page = 1, int Take = 20)
        : IQuery<PagedResult<BookEditionDto>>;
}
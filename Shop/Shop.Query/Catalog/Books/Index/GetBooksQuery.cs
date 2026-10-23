using Common.Query;
using Common.Query.Pagination;
using Shop.Query.Catalog.Books.Index.DTOs;

namespace Shop.Query.Catalog.Books.Index
{
    public sealed record GetBooksQuery(int Page = 1, int Take = 20, string? Text = null)
        : IQuery<PagedResult<BookSummaryDto>>;
}
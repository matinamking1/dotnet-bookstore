using Common.Query;
using Common.Query.Pagination;
using Shop.Query.Catalog.Books;

namespace Shop.Query.Catalog.Authors.Books.Index
{
    public record GetAuthorBooksQuery(long AuthorId, int Page = 1, int Take = 20) : IQuery<PagedResult<BookSummaryDto>>;
}
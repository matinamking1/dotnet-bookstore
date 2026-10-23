using Common.Query;
using Common.Query.Pagination;
using Shop.Query.Catalog.Authors.Index.DTOs;

namespace Shop.Query.Catalog.Authors.Index
{
    public record GetAuthorsQuery(int Page = 1, int Take = 20, string? Text = null)
        : IQuery<PagedResult<AuthorSummaryDto>>;
}
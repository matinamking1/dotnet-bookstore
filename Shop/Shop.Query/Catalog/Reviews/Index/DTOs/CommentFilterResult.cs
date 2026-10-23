using Shop.Query.Catalog.Reviews.Index.Filters;
using Shop.Query.Catalog.Reviews.Shared.DTOs;
using Common.Query.Pagination;

namespace Shop.Query.Catalog.Reviews.Index.DTOs
{
    public class CommentFilterResult : PagedFilterResult<CommentDto, CommentFilterParam>
    {
    }
}

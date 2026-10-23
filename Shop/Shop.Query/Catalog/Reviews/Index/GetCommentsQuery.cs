using Shop.Query.Catalog.Reviews.Index.DTOs;
using Shop.Query.Catalog.Reviews.Index.Filters;
using Common.Query;

namespace Shop.Query.Catalog.Reviews.Index
{
    public class GetCommentsQuery : PagedQuery<CommentFilterResult, CommentFilterParam>
    {
        public GetCommentsQuery(CommentFilterParam filterParams) : base(filterParams)
        {
        }
    }
}
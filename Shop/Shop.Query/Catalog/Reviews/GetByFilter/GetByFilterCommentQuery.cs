using Common.Query;
using Shop.Query.Comment.DTOs.Filter;

namespace Shop.Query.Comment.GetByFilter
{
    public class GetByFilterCommentQuery : PagedQuery<CommentFilterResult, CommentFilterParam>
    {
        public GetByFilterCommentQuery(CommentFilterParam filterParams) : base(filterParams)
        {
        }
    }
}
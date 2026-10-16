using Common.Query;
using Shop.Query.Comment.DTOs.Filter;

namespace Shop.Query.Comment.GetByFilter
{
    public class GetByFilterCommentQuery : AbstractQueryFilter<CommentFilterResult, CommentFilterParam>
    {
        public GetByFilterCommentQuery(CommentFilterParam filterParams) : base(filterParams)
        {
        }
    }
}
using Shop.Query.Catalog.Reviews.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Catalog.Reviews.Show
{
    public record GetCommentByIdQuery : IQuery<CommentDto?>
    {
        public long CommentId { get; set; }
    }
}
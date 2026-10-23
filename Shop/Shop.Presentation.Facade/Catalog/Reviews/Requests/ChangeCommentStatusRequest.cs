using Shop.Domain.Catalog.Reviews.Enums;

namespace Shop.Presentation.Facade.Catalog.Reviews.Requests
{
    public sealed record ChangeCommentStatusRequest(CommentStatus CommentStatus)
    {
        public override string ToString() => "ChangeCommentStatusRequest { [redacted] }";
    }
}

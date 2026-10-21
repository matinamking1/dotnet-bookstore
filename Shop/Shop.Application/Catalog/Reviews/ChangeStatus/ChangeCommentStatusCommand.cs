using Common.Application;
using Shop.Domain.Catalog.Reviews.Enums;

namespace Shop.Application.Catalog.Reviews.ChangeStatus
{
    public record ChangeCommentStatusCommand : IBaseCommand
    {
        public long Id { get; private set; }
        public CommentStatus CommentStatus { get; private set; }

        public ChangeCommentStatusCommand(long id, CommentStatus commentStatus)
        {
            Id = id;
            CommentStatus = commentStatus;
        }
    }
}
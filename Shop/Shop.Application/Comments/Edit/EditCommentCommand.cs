using Common.Application;

namespace Shop.Application.Comments.Edit
{
    public record EditCommentCommand : IBaseCommand
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long ProductId { get; set; }
        public string Text { get; set; }
    }
}
using Common.Application;

namespace Shop.Application.Comments.Create
{
    public record CreateCommentCommand : IBaseCommand
    {
        public long UserId { get; set; }
        public long ProductId { get; set; }
        public string Text { get; set; }
    }
}
using Common.Application;

namespace Shop.Application.Comments.Create
{
    public record CreateCommentCommand : IBaseCommand
    {
        public long UserId { get; set; }
        public long BookId { get; set; }
        public string Text { get; set; }
    }
}
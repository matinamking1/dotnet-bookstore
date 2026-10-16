using Common.Application;

namespace Shop.Application.Catalog.Reviews.Edit
{
    public record EditCommentCommand : IBaseCommand
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long BookId { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
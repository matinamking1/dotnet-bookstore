using Common.Application;

namespace Shop.Application.Catalog.Reviews.Create
{
    public record CreateCommentCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long BookId { get; private set; }
        public string Text { get; private set; } = string.Empty;

        public CreateCommentCommand(long userId, long bookId, string text)
        {
            UserId = userId;
            BookId = bookId;
            Text = text;
        }
    }
}
using Common.Application;

namespace Shop.Application.Catalog.Reviews.Edit
{
    public record EditCommentCommand : IBaseCommand
    {
        public long Id { get; private set; }
        public long UserId { get; private set; }
        public long BookId { get; private set; }
        public string Text { get; private set; } = string.Empty;

        public EditCommentCommand(long id, long userId, long bookId, string text)
        {
            Id = id;
            UserId = userId;
            BookId = bookId;
            Text = text;
        }
    }
}
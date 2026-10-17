using Common.Domain;
using Shop.Domain.Catalog.Reviews.Enums;

namespace Shop.Domain.Catalog.Reviews
{
    public sealed class Comment : AggregateRoot
    {
        public long UserId { get; private set; }
        public long BookId { get; private set; }
        public string Text { get; private set; } = string.Empty;
        public CommentStatus CommentStatus { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Comment()
        {
        }

        public Comment(long userId, long bookId, string text)
        {
            UserId = DomainGuard.Id(userId, nameof(UserId));
            BookId = DomainGuard.Id(bookId, nameof(BookId));
            Text = DomainGuard.Text(text, nameof(Text), 4000);
        }

        public void Edit(string text)
        {
            Text = DomainGuard.Text(text, nameof(Text), 4000);
            CommentStatus = CommentStatus.Pending;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeStatus(CommentStatus status)
        {
            CommentStatus = DomainGuard.EnumValue(status);
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.CommentAgg.Enums;

namespace Shop.Domain.CommentAgg
{
    public class Comment : AggregateRoot
    {
        public long UserId { get; private set; }
        public long ProductId { get; private set; }
        private string _text;

        public string Text
        {
            get;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Text));

                _text = value;
            }
        }

        public CommentStatus CommentStatus { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public Comment(long userId, long productId, string text)
        {
            UserId = userId;
            ProductId = productId;
            Text = text;
            CommentStatus = CommentStatus.Pending;
        }

        public void Edit(string text)
        {
            Text = text;
            UpdatedAt = DateTime.Now;
        }

        public void ChangeStatus(CommentStatus commentStatus)
        {
            CommentStatus = commentStatus;
            UpdatedAt = DateTime.Now;
        }
    }
}
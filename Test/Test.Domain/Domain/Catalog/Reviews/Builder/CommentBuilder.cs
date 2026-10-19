using Shop.Domain.Catalog.Reviews;

namespace Test.Domain.Domain.Catalog.Reviews.Builder
{
    internal sealed class CommentBuilder
    {
        private long _userId = 1;
        private long _bookId = 1;
        private string _text = "Test book review";

        public CommentBuilder SetUserId(long userId)
        {
            _userId = userId;
            return this;
        }

        public CommentBuilder SetBookId(long bookId)
        {
            _bookId = bookId;
            return this;
        }

        public CommentBuilder SetText(string text)
        {
            _text = text;
            return this;
        }

        public Comment Build()
        {
            return new Comment(_userId, _bookId, _text);
        }
    }
}
namespace Shop.Domain.Catalog.Books
{
    public sealed class BookAuthor
    {
        public long BookId { get; private set; }
        public long AuthorId { get; private set; }

        private BookAuthor()
        {
        }

        internal BookAuthor(long bookId, long authorId)
        {
            BookId = bookId;
            AuthorId = DomainGuard.Id(authorId, nameof(AuthorId));
        }
    }
}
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
            BookId = DomainGuard.Id(bookId, nameof(BookId));
            AuthorId = DomainGuard.Id(authorId, nameof(AuthorId));
        }
    }
}
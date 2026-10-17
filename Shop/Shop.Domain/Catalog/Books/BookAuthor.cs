namespace Shop.Domain.Catalog.Books
{
    // Association owned by Book; Author remains an independent aggregate.
    public sealed class BookAuthor
    {
        public long AuthorId { get; private set; }

        private BookAuthor()
        {
        }

        internal BookAuthor(long authorId) => AuthorId = DomainGuard.Id(authorId, nameof(AuthorId));
    }
}
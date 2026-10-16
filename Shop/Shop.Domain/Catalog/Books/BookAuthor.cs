namespace Shop.Domain.Catalog.Books
{
    public class BookAuthor
    {
        public string Name { get; private set; }
        public BookAuthor(string name) => Name = DomainGuard.Text(name, nameof(Name), 200);
    }
}
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Books
{
    internal class BookRepository : BaseRepository<Book>, IBookRepository
    {
        public BookRepository(ShopContext context) : base(context)
        {
        }
    }
}
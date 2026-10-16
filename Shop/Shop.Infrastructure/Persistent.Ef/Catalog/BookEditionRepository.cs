using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Infrastructure._Utilities;
namespace Shop.Infrastructure.Persistent.Ef.Catalog
{
    internal class BookEditionRepository : BaseRepository<BookEdition>, IBookEditionRepository
    {
        public BookEditionRepository(ShopContext context) : base(context) { }
    }
}

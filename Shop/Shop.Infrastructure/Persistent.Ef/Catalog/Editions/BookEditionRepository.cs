using Shop.Domain.Catalog.Editions;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;
namespace Shop.Infrastructure.Persistent.Ef.Catalog.Editions
{
    internal class BookEditionRepository : BaseRepository<BookEdition>, IBookEditionRepository
    {
        public BookEditionRepository(ShopContext context) : base(context) { }
    }
}

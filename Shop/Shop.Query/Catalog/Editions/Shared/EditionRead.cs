using Shop.Query.Catalog.Editions.Shared.DTOs;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Query.Catalog.Editions.Shared
{
    internal static class EditionRead
    {
        public static IQueryable<BookEditionDto> Query(ShopContext context, long? bookId = null, long? editionId = null)
        {
            var query = context.BookEditions.AsQueryable();
            if (bookId.HasValue) query = query.Where(x => x.BookId == bookId);
            if (editionId.HasValue) query = query.Where(x => x.Id == editionId);
            return query.OrderBy(x => x.Id).Select(x => new BookEditionDto(x.Id, x.BookId, x.Isbn, x.Publisher,
                x.Translator, x.Language, x.PublicationYear, x.EditionNumber, x.PageCount, x.Format));
        }
    }
}
using Common.Query;
using Shop.Query.Catalog.Books.Show.DTOs;

namespace Shop.Query.Catalog.Books.Show
{
    public sealed record GetBookByIdQuery(long BookId) : IQuery<BookDetailsDto?>;
}
using Shop.Query.Catalog.Editions.Shared.DTOs;
using Common.Query;

namespace Shop.Query.Catalog.Editions.Show
{
    public sealed record GetBookEditionByIdQuery(long EditionId) : IQuery<BookEditionDto?>;
}
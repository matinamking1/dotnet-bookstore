using Common.Query;
using Common.Query.Pagination;
using Shop.Query.Catalog.Books.Index.Search.DTOs;

namespace Shop.Query.Marketplace.Listings.Books.Index
{
    public sealed record GetBookOffersQuery(long BookId, int Page = 1, int Take = 20)
        : IQuery<PagedResult<BookOfferDto>>;
}
using Common.Query;
using Shop.Query.Catalog.Books.Index.Search.DTOs;

namespace Shop.Query.Marketplace.Listings.Show
{
    public sealed record GetListingByIdQuery(long ListingId) : IQuery<BookOfferDto?>;
}
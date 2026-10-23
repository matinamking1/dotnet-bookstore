using Common.Query.Pagination;
using Common.Query;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Query.Catalog.Books.Index.Search.DTOs;

namespace Shop.Query.Catalog.Books.Index.Search
{
    public record SearchBooksQuery(
        string? Text = null,
        string? Author = null,
        string? Publisher = null,
        string? Translator = null,
        string? Isbn = null,
        BookCondition? Condition = null,
        decimal? MaximumPrice = null,
        int Page = 1,
        int Take = 20) : IQuery<PagedResult<BookOfferDto>>;
}
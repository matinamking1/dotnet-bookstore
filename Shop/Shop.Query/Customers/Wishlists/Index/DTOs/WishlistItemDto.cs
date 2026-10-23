using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Query.Customers.Wishlists.Index.DTOs
{
    public sealed record WishlistItemDto(
        long Id,
        long BookId,
        long? BookEditionId,
        string Title,
        decimal? MaximumPrice,
        BookCondition? WorstAcceptableCondition);
}
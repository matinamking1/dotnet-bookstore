using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Presentation.Facade.Customers.Wishlists.Requests
{
    public sealed record AddWishlistItemRequest(long BookId, long? BookEditionId, decimal? MaximumPrice, BookCondition? WorstAcceptableCondition)
    {
        public override string ToString() => "AddWishlistItemRequest { [redacted] }";
    }
}

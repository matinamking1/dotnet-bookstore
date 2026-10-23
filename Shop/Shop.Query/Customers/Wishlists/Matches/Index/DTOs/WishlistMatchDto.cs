namespace Shop.Query.Customers.Wishlists.Matches.Index.DTOs
{
    public record WishlistMatchDto(
        long WishlistItemId,
        long ListingId,
        long BookEditionId,
        string Title,
        decimal Price);
}
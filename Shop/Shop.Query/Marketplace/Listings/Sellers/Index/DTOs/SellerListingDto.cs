using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Query.Marketplace.Listings.Sellers.Index.DTOs
{
    public sealed record SellerListingDto(
        long Id,
        long BookEditionId,
        decimal Price,
        int Count,
        int? DiscountPercentage,
        bool IsActive,
        BookCondition Condition,
        string ConditionDescription,
        string? ActualImageName);
}
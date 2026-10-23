using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Presentation.Facade.Marketplace.Listings.Requests
{
    public sealed record CreateListingRequest(long BookEditionId, decimal Price, int Count, int? DiscountPercentage, BookCondition Condition, string ConditionDescription, string? ActualImageName)
    {
        public override string ToString() => "CreateListingRequest { [redacted] }";
    }
}

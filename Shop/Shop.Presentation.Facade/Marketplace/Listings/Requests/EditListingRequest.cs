using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Presentation.Facade.Marketplace.Listings.Requests
{
    public sealed record EditListingRequest(decimal Price, int Count, int? DiscountPercentage, BookCondition Condition, string ConditionDescription, string? ActualImageName)
    {
        public override string ToString() => "EditListingRequest { [redacted] }";
    }
}

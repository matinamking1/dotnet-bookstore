using Common.Application;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Application.Marketplace.Listings.Edit
{
    public record EditListingCommand : IBaseCommand
    {
        public long SellerId { get; private set; }
        public long ListingId { get; private set; }
        public decimal Price { get; private set; }
        public int Count { get; private set; }
        public int? DiscountPercentage { get; private set; }
        public BookCondition Condition { get; private set; }
        public string ConditionDescription { get; private set; }
        public string? ActualImageName { get; private set; }

        public EditListingCommand(
            long sellerId,
            long listingId,
            decimal price,
            int count,
            int? discountPercentage,
            BookCondition condition,
            string conditionDescription,
            string? actualImageName
        )
        {
            SellerId = sellerId;
            ListingId = listingId;
            Price = price;
            Count = count;
            DiscountPercentage = discountPercentage;
            Condition = condition;
            ConditionDescription = conditionDescription;
            ActualImageName = actualImageName;
        }
    }
}
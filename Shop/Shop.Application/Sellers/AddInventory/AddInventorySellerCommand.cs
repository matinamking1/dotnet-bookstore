using Common.Application;
using Shop.Domain.Marketplace.Listings;
namespace Shop.Application.Sellers.AddInventory
{
    public record AddInventorySellerCommand(long SellerId, long BookEditionId, decimal Price, int Count,
        int? DiscountPercentage, BookCondition Condition, string ConditionDescription, string? ActualImageName) : IBaseCommand;
}

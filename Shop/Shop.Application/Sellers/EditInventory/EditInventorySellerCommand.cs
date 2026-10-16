using Common.Application;
using Shop.Domain.Marketplace.Listings;
namespace Shop.Application.Sellers.EditInventory
{
    public record EditInventorySellerCommand(long SellerId, long InventoryId, decimal Price, int Count,
        int? DiscountPercentage, BookCondition Condition, string ConditionDescription, string? ActualImageName) : IBaseCommand;
}

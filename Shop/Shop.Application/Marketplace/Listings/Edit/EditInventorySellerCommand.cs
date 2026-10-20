using Common.Application;
using Shop.Domain.Marketplace.Listings.Enums;
namespace Shop.Application.Marketplace.Listings.Edit
{
    public record EditInventorySellerCommand(long SellerId, long InventoryId, decimal Price, int Count,
        int? DiscountPercentage, BookCondition Condition, string ConditionDescription, string? ActualImageName) : IBaseCommand;
}

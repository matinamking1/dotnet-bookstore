using Common.Application;
using Shop.Domain.Marketplace.Listings.Enums;
namespace Shop.Application.Marketplace.Listings.Create
{
    public record AddInventorySellerCommand(long SellerId, long BookEditionId, decimal Price, int Count,
        int? DiscountPercentage, BookCondition Condition, string ConditionDescription, string? ActualImageName) : IBaseCommand;
}

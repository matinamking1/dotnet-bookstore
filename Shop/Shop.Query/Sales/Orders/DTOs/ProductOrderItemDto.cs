using Common.Query.Dtos;
using Common.Query;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Query.Orders.DTOs
{
    public class ProductOrderItemDto : BaseDto
    {
        public long BookEditionId { get; set; }
        public long SellerId { get; set; }
        public string? Isbn { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string? Translator { get; set; }
        public BookCondition Condition { get; set; }
        public string ConditionDescription { get; set; } = string.Empty;
        public string ProductTitle { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string ImageName { get; set; } = string.Empty;
    }
}
using Shop.Application.Marketplace.Listings.Create;
using Shop.Application.Marketplace.Listings.Edit;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Test.Application.Marketplace.Listings.Support
{
    internal sealed class ListingCommandInput
    {
        public long SellerId { get; set; } = 42;
        public long BookEditionId { get; set; } = 20;
        public long ListingId { get; set; } = 84;
        public decimal Price { get; set; } = 10000m;
        public int Count { get; set; } = 5;
        public int? Discount { get; set; }
        public BookCondition Condition { get; set; } = BookCondition.New;
        public string Description { get; set; } = "Condition description";
        public string? Image { get; set; }

        public CreateListingCommand Create() =>
            new(SellerId, BookEditionId, Price, Count, Discount, Condition, Description, Image);

        public EditListingCommand Edit() =>
            new(SellerId, ListingId, Price, Count, Discount, Condition, Description, Image);
    }
}
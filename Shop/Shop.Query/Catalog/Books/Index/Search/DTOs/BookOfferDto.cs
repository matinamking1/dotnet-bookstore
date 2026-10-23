using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Query.Catalog.Books.Index.Search.DTOs
{
    public class BookOfferDto
    {
        public long ListingId { get; set; }
        public long BookId { get; set; }
        public long BookEditionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Isbn { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string? Translator { get; set; }
        public string ShopName { get; set; } = string.Empty;
        public string ImageName { get; set; } = string.Empty;
        public BookCondition Condition { get; set; }
        public decimal Price { get; set; }
        public int AvailableCount { get; set; }
    }
}
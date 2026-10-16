using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Marketplace.Listings;

namespace Shop.Domain.Sales.Orders
{
    public class OrderItem : BaseEntity
    {
        public long OrderId { get; private set; }
        public long ListingId { get; private set; }
        public decimal Price { get; private set; }
        public int Count { get; private set; }
        public PurchasedBook Book { get; private set; } = null!;
        public decimal TotalPrice => Price * Count;
        private OrderItem() { }

        internal OrderItem(long orderId, long listingId, decimal price, int count, PurchasedBook book)
        {
            OrderId = orderId;
            ListingId = DomainGuard.Id(listingId, nameof(ListingId));
            Price = DomainGuard.Amount(price, nameof(Price));
            Count = DomainGuard.Positive(count, nameof(Count));
            Book = book;
        }

        internal void ChangeCount(int count) => Count = DomainGuard.Positive(count, nameof(Count));
    }

    public record PurchasedBook
    {
        public long BookId { get; private set; }
        public long BookEditionId { get; private set; }
        public long SellerId { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string? Isbn { get; private set; }
        public string Publisher { get; private set; } = string.Empty;
        public string? Translator { get; private set; }
        public string ShopName { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;
        public string ImageName { get; private set; } = string.Empty;
        public BookCondition Condition { get; private set; }
        public string ConditionDescription { get; private set; } = string.Empty;
        private PurchasedBook() { }

        public PurchasedBook(long bookId, long bookEditionId, long sellerId, string title, string? isbn,
            string publisher, string? translator, string shopName, string slug, string imageName,
            BookCondition condition, string conditionDescription)
        {
            BookId = DomainGuard.Id(bookId, nameof(BookId));
            BookEditionId = DomainGuard.Id(bookEditionId, nameof(BookEditionId));
            SellerId = DomainGuard.Id(sellerId, nameof(SellerId));
            Title = DomainGuard.Text(title, nameof(Title), 200);
            Isbn = Catalog.Editions.BookEdition.NormalizeIsbn(isbn);
            Publisher = DomainGuard.Text(publisher, nameof(Publisher), 200);
            Translator = translator == null ? null : DomainGuard.Text(translator, nameof(Translator), 200);
            ShopName = DomainGuard.Text(shopName, nameof(ShopName), 200);
            Slug = DomainGuard.Text(slug, nameof(Slug), 200);
            ImageName = DomainGuard.Text(imageName, nameof(ImageName), 120);
            Condition = DomainGuard.EnumValue(condition);
            ConditionDescription = DomainGuard.Text(conditionDescription, nameof(ConditionDescription), 2000);
        }
    }
}

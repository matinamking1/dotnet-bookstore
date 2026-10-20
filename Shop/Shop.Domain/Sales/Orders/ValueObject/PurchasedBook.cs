using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Domain.Sales.Orders.ValueObject
{
    public sealed record PurchasedBook
    {
        public long BookId { get; private set; }
        public long BookEditionId { get; private set; }
        public long SellerId { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string? Isbn { get; private set; }
        public string Publisher { get; private set; } = string.Empty;
        public string? Translator { get; private set; }
        public string ShopName { get; private set; } = string.Empty;
        private Slug? _slug;

        public Slug Slug
        {
            get => _slug ?? throw new InvalidOperationException("Slug has not been materialized.");
            private set => _slug = value;
        }

        public string ImageName { get; private set; } = string.Empty;
        public BookCondition Condition { get; private set; }
        public string ConditionDescription { get; private set; } = string.Empty;

        private PurchasedBook()
        {
        }

        public PurchasedBook(long bookId, long bookEditionId, long sellerId, string title, string? isbn,
            string publisher, string? translator, string shopName, Slug slug, string imageName,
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
            Slug = DomainGuard.Required(slug, nameof(slug));
            ImageName = DomainGuard.Text(imageName, nameof(ImageName), 120);
            Condition = DomainGuard.EnumValue(condition);
            ConditionDescription = DomainGuard.Text(conditionDescription, nameof(ConditionDescription), 2000);
        }
    }
}
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Domain.Shared.ValueObject;

namespace Test.Domain.Domain.Sales.Orders.Builder.ValueObject
{
    internal sealed class PurchasedBookBuilder
    {
        private long _bookId = 1;
        private long _bookEditionId = 1;
        private long _sellerId = 1;
        private string _title = "Test Book";
        private string? _isbn;
        private string _publisher = "Test Publisher";
        private string? _translator;
        private string _shopName = "Test Shop";
        private Slug _slug = new("test-book");
        private string _imageName = "book.jpg";
        private BookCondition _condition = BookCondition.New;
        private string _conditionDescription = "New book";

        public PurchasedBookBuilder SetBookId(long bookId)
        {
            _bookId = bookId;
            return this;
        }

        public PurchasedBookBuilder SetBookEditionId(long bookEditionId)
        {
            _bookEditionId = bookEditionId;
            return this;
        }

        public PurchasedBookBuilder SetSellerId(long sellerId)
        {
            _sellerId = sellerId;
            return this;
        }

        public PurchasedBookBuilder SetTitle(string title)
        {
            _title = title;
            return this;
        }

        public PurchasedBookBuilder SetIsbn(string? isbn)
        {
            _isbn = isbn;
            return this;
        }

        public PurchasedBookBuilder SetPublisher(string publisher)
        {
            _publisher = publisher;
            return this;
        }

        public PurchasedBookBuilder SetTranslator(string? translator)
        {
            _translator = translator;
            return this;
        }

        public PurchasedBookBuilder SetShopName(string shopName)
        {
            _shopName = shopName;
            return this;
        }

        public PurchasedBookBuilder SetSlug(Slug slug)
        {
            _slug = slug;
            return this;
        }

        public PurchasedBookBuilder SetImageName(string imageName)
        {
            _imageName = imageName;
            return this;
        }

        public PurchasedBookBuilder SetCondition(BookCondition condition)
        {
            _condition = condition;
            return this;
        }

        public PurchasedBookBuilder SetConditionDescription(string conditionDescription)
        {
            _conditionDescription = conditionDescription;
            return this;
        }

        public PurchasedBook Build()
        {
            return new PurchasedBook(_bookId, _bookEditionId, _sellerId, _title, _isbn,
                _publisher, _translator, _shopName, _slug, _imageName, _condition, _conditionDescription);
        }
    }
}
using Shop.Domain.Marketplace.Listings;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Test.Domain.Domain.Marketplace.Listings.Builder
{
    internal sealed class ListingBuilder
    {
        private long _sellerId = 1;
        private long _bookEditionId = 1;
        private int _count = 10;
        private decimal _price = 100000m;
        private int? _discountPercentage = null;
        private BookCondition _condition = BookCondition.New;
        private string _conditionDescription = "New book";
        private string? _actualImageName = null;

        public ListingBuilder SetSellerId(long sellerId)
        {
            _sellerId = sellerId;
            return this;
        }

        public ListingBuilder SetBookEditionId(long bookEditionId)
        {
            _bookEditionId = bookEditionId;
            return this;
        }

        public ListingBuilder SetCount(int count)
        {
            _count = count;
            return this;
        }

        public ListingBuilder SetPrice(decimal price)
        {
            _price = price;
            return this;
        }

        public ListingBuilder SetDiscountPercentage(int? discountPercentage)
        {
            _discountPercentage = discountPercentage;
            return this;
        }

        public ListingBuilder SetCondition(BookCondition condition)
        {
            _condition = condition;
            return this;
        }

        public ListingBuilder SetConditionDescription(string conditionDescription)
        {
            _conditionDescription = conditionDescription;
            return this;
        }

        public ListingBuilder SetActualImageName(string? actualImageName)
        {
            _actualImageName = actualImageName;
            return this;
        }

        public Listing Build()
        {
            return new Listing(_sellerId, _bookEditionId, _count, _price,
                _discountPercentage, _condition, _conditionDescription, _actualImageName);
        }
    }
}
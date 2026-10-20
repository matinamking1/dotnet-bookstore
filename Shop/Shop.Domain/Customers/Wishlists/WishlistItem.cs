using Common.Domain;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Domain.Customers.Wishlists
{
    public sealed class WishlistItem : BaseEntity
    {
        public long WishlistId { get; private set; }
        public long BookId { get; private set; }
        public long? BookEditionId { get; private set; }
        public decimal? MaximumPrice { get; private set; }
        public BookCondition? WorstAcceptableCondition { get; private set; }

        private WishlistItem()
        {
        }

        internal WishlistItem(long wishlistId, long bookId, long? editionId, decimal? maximumPrice,
            BookCondition? condition)
        {
            WishlistId = wishlistId;
            BookId = bookId;
            BookEditionId = editionId;
            MaximumPrice = maximumPrice;
            WorstAcceptableCondition = condition;
        }

        public bool Matches(long bookId, long editionId, decimal price, BookCondition condition) =>
            BookId == bookId && (!BookEditionId.HasValue || BookEditionId == editionId) &&
            (!MaximumPrice.HasValue || price <= MaximumPrice) &&
            (!WorstAcceptableCondition.HasValue || condition <= WorstAcceptableCondition);
    }
}
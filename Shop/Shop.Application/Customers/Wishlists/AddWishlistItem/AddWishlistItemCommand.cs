using Common.Application;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Shop.Application.Customers.Wishlists.AddWishlistItem
{
    public record AddWishlistItemCommand : IBaseCommand<long>
    {
        public long UserId { get; private set; }
        public long BookId { get; private set; }
        public long? BookEditionId { get; private set; }
        public decimal? MaximumPrice { get; private set; }
        public BookCondition? WorstAcceptableCondition { get; private set; }

        public AddWishlistItemCommand(long userId, long bookId, long? bookEditionId, decimal? maximumPrice,
            BookCondition? worstAcceptableCondition)
        {
            UserId = userId;
            BookId = bookId;
            BookEditionId = bookEditionId;
            MaximumPrice = maximumPrice;
            WorstAcceptableCondition = worstAcceptableCondition;
        }
    }
}
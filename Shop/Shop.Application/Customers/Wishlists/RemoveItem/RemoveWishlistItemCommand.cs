using Common.Application;

namespace Shop.Application.Customers.Wishlists.RemoveItem
{
    public record RemoveWishlistItemCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long ItemId { get; private set; }

        public RemoveWishlistItemCommand(long userId, long itemId)
        {
            UserId = userId;
            ItemId = itemId;
        }
    }
}
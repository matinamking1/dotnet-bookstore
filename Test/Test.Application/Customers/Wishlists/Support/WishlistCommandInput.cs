using Shop.Application.Customers.Wishlists.AddItem;
using Shop.Application.Customers.Wishlists.RemoveItem;
using Shop.Domain.Marketplace.Listings.Enums;

namespace Test.Application.Customers.Wishlists.Support
{
    internal sealed class WishlistCommandInput
    {
        public long UserId { get; set; } = 42;
        public long BookId { get; set; } = 10;
        public long? BookEditionId { get; set; }
        public decimal? MaximumPrice { get; set; }
        public BookCondition? Condition { get; set; }
        public long ItemId { get; set; } = 7;
        public AddWishlistItemCommand Add() => new(UserId, BookId, BookEditionId, MaximumPrice, Condition);
        public RemoveWishlistItemCommand Remove() => new(UserId, ItemId);
    }
}
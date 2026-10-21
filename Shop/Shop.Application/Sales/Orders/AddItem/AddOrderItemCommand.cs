using Common.Application;

namespace Shop.Application.Sales.Orders.AddItem
{
    public record AddOrderItemCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public long ListingId { get; private set; }
        public int Count { get; private set; }

        public AddOrderItemCommand(long userId, long listingId, int count)
        {
            UserId = userId;
            ListingId = listingId;
            Count = count;
        }
    }
}
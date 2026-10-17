using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Marketplace.Listings;

namespace Shop.Domain.Sales.Orders
{
    public sealed class OrderItem : BaseEntity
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
}

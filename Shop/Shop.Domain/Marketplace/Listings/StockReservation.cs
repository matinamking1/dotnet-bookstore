namespace Shop.Domain.Marketplace.Listings
{
    public sealed class StockReservation
    {
        public long ListingId { get; private set; }
        public long OrderId { get; private set; }
        public int Quantity { get; private set; }
        public DateTime ExpiresAt { get; private set; }

        private StockReservation()
        {
        }

        internal StockReservation(long listingId, long orderId, int quantity, DateTime expiresAt)
        {
            ListingId = listingId;
            OrderId = orderId;
            Quantity = quantity;
            ExpiresAt = expiresAt;
        }

        internal void Renew(int quantity, DateTime expiresAt)
        {
            Quantity = quantity;
            ExpiresAt = expiresAt;
        }
    }
}
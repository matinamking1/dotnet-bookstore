using Common.Application;

namespace Shop.Application.Sellers.AddInventory
{
    public record AddInventorySellerCommand : IBaseCommand
    {
        public long SellerId { get; private set; }
        public long ProductId { get; private set; }
        public double Price { get; private set; }
        public int Count { get; private set; }
        public int? DiscountPercentage { get; private set; }

        public AddInventorySellerCommand(long sellerId, long productId, double price, int count,
            int? discountPercentage)
        {
            SellerId = sellerId;
            ProductId = productId;
            Price = price;
            Count = count;
            DiscountPercentage = discountPercentage;
        }
    }
}
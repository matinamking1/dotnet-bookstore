using Common.Application;

namespace Shop.Application.Sellers.EditInventory
{
    public class EditInventorySellerCommand : IBaseCommand
    {
        public long SellerId { get; private set; }
        public long InventoryId { get; private set; }
        public double Price { get; private set; }
        public int Count { get; private set; }
        public int? DiscountPercentage { get; private set; }

        public EditInventorySellerCommand(long sellerId, double price, int count,
            int? discountPercentage, long inventoryId)
        {
            SellerId = sellerId;
            Price = price;
            Count = count;
            DiscountPercentage = discountPercentage;
            InventoryId = inventoryId;
        }
    }
}
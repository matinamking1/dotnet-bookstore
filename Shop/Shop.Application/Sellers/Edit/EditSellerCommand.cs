using Common.Application;

namespace Shop.Application.Sellers.Edit
{
    public record EditSellerCommand : IBaseCommand
    {
        public long SellerId { get; set; }
        public long UserId { get; private set; }
        public string ShopName { get; private set; }

        public string NationalCode { get; private set; }

        public EditSellerCommand(long sellerId, long userId, string shopName, string nationalCode)
        {
            SellerId = sellerId;
            UserId = userId;
            ShopName = shopName;
            NationalCode = nationalCode;
        }
    }
}
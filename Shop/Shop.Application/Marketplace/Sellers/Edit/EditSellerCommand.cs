using Common.Application;
using Shop.Domain.Marketplace.Sellers.Enums;

namespace Shop.Application.Marketplace.Sellers.Edit
{
    public record EditSellerCommand : IBaseCommand
    {
        public long SellerId { get; private set; }
        public long UserId { get; private set; }
        public string ShopName { get; private set; }
        public string NationalCode { get; private set; }
        public SellerStatus SellerStatus { get; private set; }

        public EditSellerCommand(
            long sellerId,
            long userId,
            string shopName,
            string nationalCode,
            SellerStatus sellerStatus
        )
        {
            SellerId = sellerId;
            UserId = userId;
            ShopName = shopName;
            NationalCode = nationalCode;
            SellerStatus = sellerStatus;
        }
    }
}
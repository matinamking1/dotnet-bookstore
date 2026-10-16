using Common.Application;

namespace Shop.Application.Marketplace.Sellers.Create
{
    public record CreateSellerCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public string ShopName { get; private set; }

        public string NationalCode { get; private set; }

        public CreateSellerCommand(long userId, string shopName, string nationalCode)
        {
            UserId = userId;
            ShopName = shopName;
            NationalCode = nationalCode;
        }
    }
}
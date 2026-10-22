using Shop.Application.Marketplace.Sellers.Create;
using Shop.Application.Marketplace.Sellers.Edit;
using Shop.Application.Marketplace.Sellers.ChangeStatus;
using Shop.Domain.Marketplace.Sellers.Enums;

namespace Test.Application.Marketplace.Sellers.Support
{
    internal sealed class SellerCommandInput
    {
        public long UserId { get; set; } = 7;
        public long SellerId { get; set; } = 42;
        public string ShopName { get; set; } = "Bookshop";
        public string NationalCode { get; set; } = "9876543210";
        public SellerStatus Status { get; set; } = SellerStatus.Now;
        public CreateSellerCommand Create() => new(UserId, ShopName, NationalCode);
        public EditSellerCommand Edit() => new(SellerId, UserId, ShopName, NationalCode, Status);
        public ChangeSellerStatusCommand ChangeStatus() => new(SellerId, Status);
    }
}
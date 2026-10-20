using NSubstitute;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Test.Domain.Domain.Marketplace.Sellers.Builder
{
    internal sealed class SellerBuilder
    {
        private readonly ISellerDomainService _service = Substitute.For<ISellerDomainService>();
        private string _nationalCode = "1234567891";
        private long _userId = 1;
        private string _shopName = "Test Shop";

        public SellerBuilder()
        {
            _service.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
        }

        public SellerBuilder SetNationalCode(string nationalCode)
        {
            _nationalCode = nationalCode;
            return this;
        }

        public SellerBuilder SetUserId(long userId)
        {
            _userId = userId;
            return this;
        }

        public SellerBuilder SetShopName(string shopName)
        {
            _shopName = shopName;
            return this;
        }

        public SellerBuilder SetServiceCheckSellerInfo(bool isValid)
        {
            _service.CheckSellerInfo(Arg.Any<Seller>()).Returns(isValid);
            return this;
        }

        public Seller Build()
        {
            return new Seller(_nationalCode, _userId, _shopName, _service);
        }
    }
}
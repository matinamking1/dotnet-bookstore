using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Test.Domain.Domain.Marketplace
{
    public class SellerSaleTests
    {
        [Fact]
        public void Eligibility_check_is_read_only_and_sale_participation_updates_version()
        {
            var service = Substitute.For<ISellerDomainService>();
            service.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            var seller = new Seller("1234567891", 1, "Shop", service);
            var initialVersion = seller.Version;
            Assert.Throws<InvalidDomainException>(() => seller.ParticipateInSale());
            Assert.Equal(initialVersion, seller.Version);
            seller.ChangeStatus(SellerStatus.Accepted);
            var acceptedVersion = seller.Version;
            seller.EnsureCanSell();
            Assert.Equal(acceptedVersion, seller.Version);
            seller.ParticipateInSale();
            Assert.Equal(acceptedVersion + 1, seller.Version);
        }
    }
}

namespace Shop.Domain.Marketplace.Sellers.Services
{
    public interface ISellerDomainService
    {
        public bool CheckSellerInfo(Seller seller);
        public bool NationalCodeIsExist(string nationalCode);
    }
}
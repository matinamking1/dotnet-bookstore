namespace Shop.Domain.SellerAgg.Services
{
    public interface ISellerDomainService
    {
        public bool CheckSellerInfo(Seller seller);
        public bool NationalCodeIsExist(string nationalCode);
    }
}
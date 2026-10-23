using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Shop.Application.Marketplace.Sellers.Services
{
    internal sealed class SellerDomainService : ISellerDomainService
    {
        private readonly ISellerRepository _sellers;
        private readonly IUserRepository _users;

        public SellerDomainService(ISellerRepository sellers, IUserRepository users)
        {
            ArgumentNullException.ThrowIfNull(sellers);
            ArgumentNullException.ThrowIfNull(users);
            _sellers = sellers;
            _users = users;
        }

        public bool CheckSellerInfo(Seller seller)
        {
            ArgumentNullException.ThrowIfNull(seller);
            return _users.Exists(user => user.Id == seller.UserId) &&
                   !_sellers.Exists(existing => existing.UserId == seller.UserId ||
                                                existing.NationalCode == seller.NationalCode);
        }

        public bool NationalCodeIsExist(string nationalCode) =>
            _sellers.Exists(seller => seller.NationalCode == nationalCode);
    }
}

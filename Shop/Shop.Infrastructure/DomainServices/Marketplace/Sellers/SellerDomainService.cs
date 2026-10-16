using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Infrastructure.DomainServices.Marketplace.Sellers
{
    internal sealed class SellerDomainService : ISellerDomainService
    {
        private readonly ShopContext _context;

        public SellerDomainService(ShopContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            _context = context;
        }

        public bool CheckSellerInfo(Seller seller)
        {
            ArgumentNullException.ThrowIfNull(seller);
            return _context.Users.Any(user => user.Id == seller.UserId &&
                !_context.Sellers.Any(existing => existing.UserId == seller.UserId || existing.NationalCode == seller.NationalCode));
        }

        public bool NationalCodeIsExist(string nationalCode) => _context.Sellers.Any(x => x.NationalCode == nationalCode);
    }
}

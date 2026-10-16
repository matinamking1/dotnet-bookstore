using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Services;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Infrastructure.DomainServices
{
    internal class ShopDomainServices : IBookDomainService, ICategoryDomainService, IUserDomainService,
        ICityDomainService, IRoleDomainService, ISellerDomainService
    {
        private readonly ShopContext _context;
        public ShopDomainServices(ShopContext context) => _context = context;
        bool IBookDomainService.SlugIsExist(string slug) => _context.Books.Any(x => x.Slug == slug);
        bool ICategoryDomainService.SlugIsExist(string slug) => _context.Categories.Any(x => x.Slug == slug);
        public bool CategoryHierarchyIsValid(long root, long child, long leaf) =>
            _context.Categories.Any(x => x.Id == root && x.ParentId == null) &&
            _context.Categories.Any(x => x.Id == child && x.ParentId == root) &&
            _context.Categories.Any(x => x.Id == leaf && x.ParentId == child);
        public bool IsEmailExist(string email) => _context.Users.Any(x => x.Email == email);
        public bool IsPhoneNumberExist(string phoneNumber) => _context.Users.Any(x => x.PhoneNumber == phoneNumber);
        public bool CityIsValidForState(long stateId, string name, long excludingCityId = 0) =>
            _context.States.Any(x => x.Id == stateId) &&
            !_context.Cities.Any(x => x.Id != excludingCityId && x.StateId == stateId && x.Name == name);
        public bool TitleIsExist(string title) => _context.Roles.Any(x => x.Title == title);
        public bool CheckSellerInfo(Seller seller) =>
            _context.Users.Any(x => x.Id == seller.UserId) &&
            !_context.Sellers.Any(x => x.UserId == seller.UserId || x.NationalCode == seller.NationalCode);
        public bool NationalCodeIsExist(string nationalCode) => _context.Sellers.Any(x => x.NationalCode == nationalCode);
    }
}

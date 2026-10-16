using Shop.Domain.Customers.Users.Services;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Infrastructure.DomainServices.Customers.Users
{
    internal sealed class UserDomainService : IUserDomainService
    {
        private readonly ShopContext _context;

        public UserDomainService(ShopContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            _context = context;
        }

        public bool IsEmailExist(string email) => _context.Users.Any(x => x.Email == email);
        public bool IsPhoneNumberExist(string phoneNumber) => _context.Users.Any(x => x.PhoneNumber == phoneNumber);
    }
}

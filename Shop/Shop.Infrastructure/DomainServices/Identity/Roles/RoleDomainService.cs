using Shop.Domain.Identity.Roles.Services;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Infrastructure.DomainServices.Identity.Roles
{
    internal sealed class RoleDomainService : IRoleDomainService
    {
        private readonly ShopContext _context;

        public RoleDomainService(ShopContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            _context = context;
        }

        public bool TitleIsExist(string title) => _context.Roles.Any(x => x.Title == title);
    }
}

using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Infrastructure.DomainServices.Catalog.Authors
{
    internal sealed class AuthorDomainService : IAuthorDomainService
    {
        private readonly ShopContext _context;
        public AuthorDomainService(ShopContext context) => _context = context;
        public bool SlugIsInUse(Slug slug, long excludingAuthorId) =>
            _context.Authors.Any(x => x.Slug == slug && x.Id != excludingAuthorId);
    }
}

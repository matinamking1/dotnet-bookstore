using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Infrastructure.DomainServices.Catalog.Categories
{
    internal sealed class CategoryDomainService : ICategoryDomainService
    {
        private readonly ShopContext _context;

        public CategoryDomainService(ShopContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            _context = context;
        }

        public bool SlugIsExist(Slug slug) => _context.Categories.Any(x => x.Slug == slug);
    }
}

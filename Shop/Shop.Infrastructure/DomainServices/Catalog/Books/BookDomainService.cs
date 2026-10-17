using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Books.Services;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Infrastructure.DomainServices.Catalog.Books
{
    internal sealed class BookDomainService : IBookDomainService
    {
        private readonly ShopContext _context;

        public BookDomainService(ShopContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            _context = context;
        }

        public bool SlugIsExist(Slug slug) => _context.Books.Any(x => x.Slug == slug);

        public bool CategoryHierarchyIsValid(long root, long child, long leaf) =>
            (from rootCategory in _context.Categories
             join childCategory in _context.Categories on rootCategory.Id equals childCategory.ParentId
             join leafCategory in _context.Categories on childCategory.Id equals leafCategory.ParentId
             where rootCategory.Id == root && rootCategory.ParentId == null &&
                   childCategory.Id == child && leafCategory.Id == leaf
             select leafCategory.Id).Any();
    }
}

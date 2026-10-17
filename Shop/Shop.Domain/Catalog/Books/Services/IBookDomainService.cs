using Shop.Domain.Shared.ValueObject;

namespace Shop.Domain.Catalog.Books.Services
{
    public interface IBookDomainService
    {
        public bool SlugIsExist(Slug slug);
        public bool CategoryHierarchyIsValid(long root, long child, long leaf);
    }
}
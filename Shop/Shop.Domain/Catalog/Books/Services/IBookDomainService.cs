namespace Shop.Domain.Catalog.Books.Services
{
    public interface IBookDomainService
    {
        public bool SlugIsExist(string slug);
        bool CategoryHierarchyIsValid(long root, long child, long leaf);
    }
}

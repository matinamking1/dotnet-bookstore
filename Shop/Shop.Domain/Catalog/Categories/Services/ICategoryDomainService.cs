namespace Shop.Domain.Catalog.Categories.Services
{
    public interface ICategoryDomainService
    {
        public bool SlugIsExist(string slug);
    }
}
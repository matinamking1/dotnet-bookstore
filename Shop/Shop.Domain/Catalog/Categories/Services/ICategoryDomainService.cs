using Shop.Domain.Shared.ValueObject;

namespace Shop.Domain.Catalog.Categories.Services
{
    public interface ICategoryDomainService
    {
        public bool SlugIsExist(Slug slug);
    }
}
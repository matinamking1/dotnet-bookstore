using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Application.Catalog.Categories.Services
{
    internal sealed class CategoryDomainService : ICategoryDomainService
    {
        private readonly ICategoryRepository _repository;

        public CategoryDomainService(ICategoryRepository repository)
        {
            ArgumentNullException.ThrowIfNull(repository);
            _repository = repository;
        }

        public bool SlugIsExist(Slug slug) => _repository.Exists(category => category.Slug == slug);
    }
}
using Shop.Domain.Shared.ValueObject;

namespace Shop.Domain.Catalog.Authors.Services
{
    public interface IAuthorDomainService
    {
        public bool SlugIsInUse(Slug slug, long excludingAuthorId);
    }
}
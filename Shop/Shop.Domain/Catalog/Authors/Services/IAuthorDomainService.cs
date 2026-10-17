using Shop.Domain.Shared.ValueObject;
namespace Shop.Domain.Catalog.Authors.Services
{
    public interface IAuthorDomainService
    {
        bool SlugIsInUse(Slug slug, long excludingAuthorId);
    }
}

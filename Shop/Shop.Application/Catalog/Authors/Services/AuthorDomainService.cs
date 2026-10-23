using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Application.Catalog.Authors.Services
{
    internal sealed class AuthorDomainService : IAuthorDomainService
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorDomainService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public bool SlugIsInUse(Slug slug, long excludingAuthorId)
        {
            return _authorRepository.Exists(author =>
                author.Slug == slug && author.Id != excludingAuthorId);
        }
    }
}
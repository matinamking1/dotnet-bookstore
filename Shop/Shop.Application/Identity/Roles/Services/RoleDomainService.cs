using Shop.Domain.Identity.Roles.Repository;
using Shop.Domain.Identity.Roles.Services;

namespace Shop.Application.Identity.Roles.Services
{
    internal sealed class RoleDomainService : IRoleDomainService
    {
        private readonly IRoleRepository _repository;

        public RoleDomainService(IRoleRepository repository)
        {
            ArgumentNullException.ThrowIfNull(repository);
            _repository = repository;
        }

        public bool TitleIsExist(string title) => _repository.Exists(role => role.Title == title);
    }
}
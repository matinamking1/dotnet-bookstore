using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Shop.Application.Customers.Users.Services
{
    internal sealed class UserDomainService : IUserDomainService
    {
        private readonly IUserRepository _repository;

        public UserDomainService(IUserRepository repository)
        {
            ArgumentNullException.ThrowIfNull(repository);
            _repository = repository;
        }

        public bool IsEmailExist(string email) => _repository.Exists(user => user.Email == email);

        public bool IsPhoneNumberExist(string phoneNumber) =>
            _repository.Exists(user => user.PhoneNumber == phoneNumber);
    }
}
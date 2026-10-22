using Common.Application;
using Common.Application.Security;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Shop.Application.Customers.Users.Create
{
    public class CreateUserCommandHandler : IBaseCommandHandler<CreateUserCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserDomainService _userDomainService;
        private readonly IPasswordHasher _passwordHasher;

        public CreateUserCommandHandler(IUserRepository userRepository, IUserDomainService userDomainService,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _userDomainService = userDomainService;
            _passwordHasher = passwordHasher;
        }

        public async Task<OperationResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var password = _passwordHasher.Hash(request.Password);
            cancellationToken.ThrowIfCancellationRequested();
            var user = new User(request.Name, request.Family, request.PhoneNumber, request.Email, password,
                request.Gender, _userDomainService);

            cancellationToken.ThrowIfCancellationRequested();
            _userRepository.Add(user);

            cancellationToken.ThrowIfCancellationRequested();

            await _userRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
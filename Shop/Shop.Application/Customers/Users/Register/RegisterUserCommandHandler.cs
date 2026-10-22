using Common.Application;
using Common.Application.Security;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Shop.Application.Customers.Users.Register
{
    public class RegisterUserCommandHandler : IBaseCommandHandler<RegisterUserCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserDomainService _userDomainService;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserCommandHandler(IUserRepository userRepository, IUserDomainService userDomainService,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _userDomainService = userDomainService;
            _passwordHasher = passwordHasher;
        }

        public async Task<OperationResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var password = _passwordHasher.Hash(request.Password);
            cancellationToken.ThrowIfCancellationRequested();

            var userRegister = User.Register(request.Email, password, _userDomainService);

            cancellationToken.ThrowIfCancellationRequested();
            _userRepository.Add(userRegister);
            cancellationToken.ThrowIfCancellationRequested();
            await _userRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
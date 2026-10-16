using Common.Application;
using Common.Application.SecurityUtil;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Shop.Application.Users.Register
{
    public class RegisterUserCommandHandler : IBaseCommandHandler<RegisterUserCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserDomainService _userDomainService;

        public RegisterUserCommandHandler(IUserRepository userRepository, IUserDomainService userDomainService)
        {
            _userRepository = userRepository;
            _userDomainService = userDomainService;
        }

        public async Task<OperationResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var password = Sha256Hasher.Hash(request.Password);

            var userRegister = User.Register(request.Email, password, _userDomainService);

            _userRepository.Add(userRegister);
            await _userRepository.Save();

            return OperationResult.Success();
        }
    }
}
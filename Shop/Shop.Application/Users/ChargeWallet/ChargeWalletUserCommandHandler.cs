using Common.Application;
using Shop.Domain.UserAgg;
using Shop.Domain.UserAgg.Repository;

namespace Shop.Application.Users.ChargeWallet
{
    public class ChargeWalletUserCommandHandler : IBaseCommandHandler<ChargeWalletUserCommand>
    {
        private readonly IUserRepository _userRepository;

        public ChargeWalletUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(ChargeWalletUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetTracking(request.UserId);

            if (user == null)
            {
                return OperationResult.NotFound();
            }

            var wallet = new Wallet(request.Price, request.Description, request.IsFinally, request.WalletType);

            user.ChargeWallet(wallet);

            await _userRepository.Save();

            return OperationResult.Success();
        }
    }
}
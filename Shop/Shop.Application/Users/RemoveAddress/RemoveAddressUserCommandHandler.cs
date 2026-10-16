using Common.Application;
using Shop.Domain.Customers.Users.Repository;

namespace Shop.Application.Users.RemoveAddress
{
    public class RemoveAddressUserCommandHandler : IBaseCommandHandler<RemoveAddressUserCommand>
    {
        private readonly IUserRepository _userRepository;

        public RemoveAddressUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(RemoveAddressUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetTracking(request.UserId);

            if (user == null)
            {
                return OperationResult.NotFound();
            }

            user.RemoveAddress(request.GeneralInformationId);

            await _userRepository.Save();

            return OperationResult.Success();
        }
    }
}
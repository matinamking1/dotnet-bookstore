using Common.Application;
using Shop.Domain.Customers.Users.Repository;

namespace Shop.Application.Customers.Users.RemoveAddress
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
            cancellationToken.ThrowIfCancellationRequested();
            var user = await _userRepository.GetTracking(request.UserId, cancellationToken);

            if (user == null)
            {
                return OperationResult.NotFound();
            }

            user.RemoveAddress(request.GeneralInformationId);

            cancellationToken.ThrowIfCancellationRequested();

            await _userRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
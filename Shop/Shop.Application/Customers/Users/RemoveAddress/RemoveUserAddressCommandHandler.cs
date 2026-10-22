using Common.Application;
using Shop.Domain.Customers.Users.Repository;

namespace Shop.Application.Customers.Users.RemoveAddress
{
    public class RemoveUserAddressCommandHandler : IBaseCommandHandler<RemoveUserAddressCommand>
    {
        private readonly IUserRepository _userRepository;

        public RemoveUserAddressCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(RemoveUserAddressCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var user = await _userRepository.GetTracking(request.UserId, cancellationToken);

            if (user == null)
            {
                return OperationResult.NotFound();
            }

            cancellationToken.ThrowIfCancellationRequested();
            user.RemoveAddress(request.GeneralInformationId);

            cancellationToken.ThrowIfCancellationRequested();

            await _userRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
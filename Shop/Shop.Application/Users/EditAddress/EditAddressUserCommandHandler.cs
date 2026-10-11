using Common.Application;
using Shop.Domain.UserAgg.Repository;
using Shop.Domain.UserAgg.Services;

namespace Shop.Application.Users.EditAddress
{
    public class EditAddressUserCommandHandler : IBaseCommandHandler<EditAddressUserCommand>
    {
        private readonly IUserRepository _userRepository;

        public EditAddressUserCommandHandler(IUserRepository userRepository, IUserDomainService userDomainService)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(EditAddressUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetTracking(request.UserId);

            if (user == null)
            {
                return OperationResult.NotFound();
            }

            var userGeneralInformation = user.Addresses.FirstOrDefault(x => x.Id == request.UserGeneralInformationId);

            if (userGeneralInformation == null)
            {
                return OperationResult.NotFound();
            }

            user.EditAddress(userGeneralInformation);

            await _userRepository.Save();

            return OperationResult.Success();
        }
    }
}
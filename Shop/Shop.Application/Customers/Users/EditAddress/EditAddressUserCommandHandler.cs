using Common.Application;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;

namespace Shop.Application.Customers.Users.EditAddress
{
    public class EditAddressUserCommandHandler : IBaseCommandHandler<EditAddressUserCommand>
    {
        private readonly IUserRepository _userRepository;

        public EditAddressUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(EditAddressUserCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var user = await _userRepository.GetTracking(request.UserId);

            if (user == null)
            {
                return OperationResult.NotFound();
            }

            var userGeneralInformation = new UserGeneralInformation(request.CityId, request.PostalCode,
                request.PostalAddress, request.PhoneNumber, request.Name, request.Family, request.NationalCode);

            user.EditAddress(userGeneralInformation, request.UserGeneralInformationId);

            cancellationToken.ThrowIfCancellationRequested();

            await _userRepository.Save();

            return OperationResult.Success();
        }
    }
}
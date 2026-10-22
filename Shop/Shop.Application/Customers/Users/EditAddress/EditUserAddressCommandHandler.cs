using Common.Application;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Application.Customers.Users.EditAddress
{
    public class EditUserAddressCommandHandler : IBaseCommandHandler<EditUserAddressCommand>
    {
        private readonly IUserRepository _userRepository;

        public EditUserAddressCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(EditUserAddressCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var user = await _userRepository.GetTracking(request.UserId, cancellationToken);

            if (user == null)
            {
                return OperationResult.NotFound();
            }

            cancellationToken.ThrowIfCancellationRequested();
            var address = new AddressDetails(request.CityId, request.PostalCode,
                request.PostalAddress, request.PhoneNumber, request.Name, request.Family, request.NationalCode);

            user.EditAddress(address, request.UserGeneralInformationId);

            cancellationToken.ThrowIfCancellationRequested();

            await _userRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
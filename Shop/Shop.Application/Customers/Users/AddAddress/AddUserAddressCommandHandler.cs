using Common.Application;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Application.Customers.Users.AddAddress
{
    public class AddUserAddressCommandHandler : IBaseCommandHandler<AddUserAddressCommand>
    {
        private readonly IUserRepository _userRepository;

        public AddUserAddressCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(AddUserAddressCommand request, CancellationToken cancellationToken)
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

            user.AddAddress(address);

            cancellationToken.ThrowIfCancellationRequested();

            await _userRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
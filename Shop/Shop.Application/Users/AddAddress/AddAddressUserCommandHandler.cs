using Common.Application;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Shop.Application.Users.AddAddress
{
    public class AddAddressUserCommandHandler : IBaseCommandHandler<AddAddressUserCommand>
    {
        private readonly IUserRepository _userRepository;

        public AddAddressUserCommandHandler(IUserRepository userRepository, IUserDomainService userDomainService)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(AddAddressUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetTracking(request.UserId);

            if (user == null)
            {
                return OperationResult.NotFound();
            }

            var userGeneralInformation = new UserGeneralInformation(request.CityId, request.PostalCode,
                request.PostalAddress, request.PhoneNumber, request.Name, request.Family, request.NationalCode);

            user.AddAddress(userGeneralInformation);

            await _userRepository.Save();

            return OperationResult.Success();
        }
    }
}
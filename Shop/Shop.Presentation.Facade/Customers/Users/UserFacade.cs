using Common.Application;
using Common.Query.Pagination;
using MediatR;
using Shop.Application.Customers.Users.AddAddress;
using Shop.Application.Customers.Users.Create;
using Shop.Application.Customers.Users.Edit;
using Shop.Application.Customers.Users.EditAddress;
using Shop.Application.Customers.Users.RemoveAddress;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Customers.Users.Requests;
using Shop.Presentation.Facade.Files;
using Shop.Presentation.Facade.Security;
using Shop.Query.Customers.Users.Index;
using Shop.Query.Customers.Users.Index.DTOs;
using Shop.Query.Customers.Users.Show;
using Shop.Query.Customers.Users.Show.DTOs;

namespace Shop.Presentation.Facade.Customers.Users
{
    internal sealed class UserFacade : IUserFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public UserFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> AddUserAddressAsync(AddUserAddressRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new AddUserAddressCommand(_actor.RequireUserId(), request.CityId, request.PostalCode, request.PostalAddress, request.PhoneNumber, request.Name, request.Family, request.NationalCode), cancellationToken);
        }

        public async Task<OperationResult> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageUsers);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateUserCommand(request.Name, request.Family, request.PhoneNumber, request.Email, request.Password, request.Gender), cancellationToken);
        }

        public async Task<OperationResult> EditUserAsync(EditUserRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditUserCommand(request.Name, request.Family, request.PhoneNumber, request.Email, request.Gender, _actor.RequireUserId(), request.AvatarName == null ? null : new FormFileAdapter(request.AvatarName)), cancellationToken);
        }

        public async Task<OperationResult> EditUserAddressAsync(long userGeneralInformationId, EditUserAddressRequest request, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditUserAddressCommand(_actor.RequireUserId(), request.CityId, request.PostalCode, request.PostalAddress, request.PhoneNumber, request.Name, request.Family, request.NationalCode, userGeneralInformationId), cancellationToken);
        }

        public async Task<OperationResult> RemoveUserAddressAsync(long generalInformationId, CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new RemoveUserAddressCommand(_actor.RequireUserId(), generalInformationId), cancellationToken);
        }

        public async Task<PagedResult<UserSummaryDto>> GetUsersAsync(int page, int take, string? text, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageUsers);
            return await _sender.Send(new GetUsersQuery(page, take, text), cancellationToken);
        }

        public Task<UserProfileDto?> GetManagedUserAsync(long userId, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageUsers);
            return _sender.Send(new GetUserProfileQuery(userId), cancellationToken);
        }

        public async Task<UserProfileDto?> GetUserProfileAsync(CancellationToken cancellationToken)
        {
            _actor.RequireUserId();
            return await _sender.Send(new GetUserProfileQuery(_actor.RequireUserId()), cancellationToken);
        }

        public Task<OperationResult> SetRolesAsync(long userId, SetUserRolesRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageRoles);
            ArgumentNullException.ThrowIfNull(request);
            return _sender.Send(new Shop.Application.Customers.Users.SetRoles.SetUserRolesCommand(userId, request.RoleIds), cancellationToken);
        }
    }
}

using Common.Application;
using Common.Query.Pagination;
using Shop.Presentation.Facade.Customers.Users.Requests;
using Shop.Query.Customers.Users.Index.DTOs;
using Shop.Query.Customers.Users.Show.DTOs;

namespace Shop.Presentation.Facade.Customers.Users
{
    public interface IUserFacade
    {
        Task<OperationResult> SetRolesAsync(long userId, SetUserRolesRequest request, CancellationToken cancellationToken);
        Task<OperationResult> AddUserAddressAsync(AddUserAddressRequest request, CancellationToken cancellationToken);
        Task<OperationResult> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditUserAsync(EditUserRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditUserAddressAsync(long userGeneralInformationId, EditUserAddressRequest request, CancellationToken cancellationToken);
        Task<OperationResult> RemoveUserAddressAsync(long generalInformationId, CancellationToken cancellationToken);
        Task<PagedResult<UserSummaryDto>> GetUsersAsync(int page, int take, string? text, CancellationToken cancellationToken);
        Task<UserProfileDto?> GetManagedUserAsync(long userId, CancellationToken cancellationToken);
        Task<UserProfileDto?> GetUserProfileAsync(CancellationToken cancellationToken);
    }
}

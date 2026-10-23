using Common.Application;
using Common.Application.Security;

namespace Shop.Presentation.Facade.Identity.Authentication
{
    public interface IAuthenticationFacade
    {
        Task<OperationResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
        Task<AccessTokens?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
        Task<AccessTokens?> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken);
        Task<bool> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken);
        Task LogoutAsync(bool allSessions, CancellationToken cancellationToken);
    }
}

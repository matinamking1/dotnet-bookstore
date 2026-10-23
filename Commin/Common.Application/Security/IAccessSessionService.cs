namespace Common.Application.Security
{
    public interface IAccessSessionService
    {
        Task<AccessTokens?> LoginAsync(string email, string password, CancellationToken cancellationToken);
        Task<AccessTokens?> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
        Task<AuthenticatedAccount?> AuthenticateAsync(string accessToken, CancellationToken cancellationToken);
        Task<bool> ChangePasswordAsync(long userId, string currentPassword, string newPassword, CancellationToken cancellationToken);
        Task CleanupAsync(CancellationToken cancellationToken);
        Task RevokeAsync(long userId, Guid? sessionId, CancellationToken cancellationToken);
    }
}

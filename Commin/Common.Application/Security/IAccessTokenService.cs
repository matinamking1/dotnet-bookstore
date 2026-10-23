namespace Common.Application.Security
{
    public interface IAccessTokenService
    {
        string Create(long userId, Guid sessionId, DateTime expiresAt);
        Task<AccessTokenIdentity?> ValidateAsync(string token, CancellationToken cancellationToken);
    }
}

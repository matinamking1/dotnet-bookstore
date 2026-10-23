namespace Common.Application.Security
{
    public sealed record AccessTokenIdentity(long UserId, Guid SessionId);
}

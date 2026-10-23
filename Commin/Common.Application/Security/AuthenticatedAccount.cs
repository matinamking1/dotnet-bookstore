namespace Common.Application.Security
{
    public sealed record AuthenticatedAccount(long UserId, long? SellerId, Guid SessionId, IReadOnlyList<int> Permissions);
}

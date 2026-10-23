namespace Shop.Infrastructure.Security.Sessions
{
    internal sealed class UsedRefreshToken
    {
        public string Hash { get; set; } = string.Empty;
        public Guid SessionId { get; set; }
    }
}

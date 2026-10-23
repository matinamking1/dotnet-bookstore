namespace Shop.Infrastructure.Security.Sessions
{
    internal sealed class AccessSession
    {
        public Guid Id { get; set; }
        public long UserId { get; set; }
        public long UserVersion { get; set; }
        public string AccessHash { get; set; } = string.Empty;
        public string RefreshHash { get; set; } = string.Empty;
        public DateTime AccessExpiresAt { get; set; }
        public DateTime RefreshExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public long Version { get; set; }
    }
}

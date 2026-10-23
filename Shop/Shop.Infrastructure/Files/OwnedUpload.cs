namespace Shop.Infrastructure.Files
{
    internal sealed class OwnedUpload
    {
        public string FileName { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public long UserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

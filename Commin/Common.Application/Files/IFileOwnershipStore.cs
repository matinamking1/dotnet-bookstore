namespace Common.Application.Files
{
    public interface IFileOwnershipStore
    {
        Task RecordAsync(long userId, string area, string fileName, CancellationToken cancellationToken);
        Task<bool> IsOwnedAsync(long userId, string area, string fileName, CancellationToken cancellationToken);
    }
}

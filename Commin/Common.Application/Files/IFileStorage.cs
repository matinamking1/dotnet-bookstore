namespace Common.Application.Files
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(IUploadedFile file, string storageArea, CancellationToken cancellationToken = default);
        Task DeleteAsync(string storageArea, string fileName, CancellationToken cancellationToken = default);
    }
}

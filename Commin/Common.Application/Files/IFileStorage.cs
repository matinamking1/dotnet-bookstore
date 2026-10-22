namespace Common.Application.Files
{
    public interface IFileStorage
    {
        public Task<string> SaveAsync(IUploadedFile file, string storageArea,
            CancellationToken cancellationToken = default);

        public Task DeleteAsync(string storageArea, string fileName, CancellationToken cancellationToken = default);
    }
}
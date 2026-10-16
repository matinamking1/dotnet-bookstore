using Common.Application.Files;

namespace Shop.Infrastructure.Files
{
    public sealed class LocalFileStorage : IFileStorage
    {
        private const int BufferSize = 81920;
        private readonly LocalFileStorageOptions _options;

        public LocalFileStorage(LocalFileStorageOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            _options = options;
        }

        public LocalFileStorage(string root, IReadOnlyDictionary<string, string> storageAreas)
            : this(new LocalFileStorageOptions(root, storageAreas)) { }

        private string DirectoryFor(string storageArea)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(storageArea);
            return _options.StorageAreas.TryGetValue(storageArea, out var path)
                ? path : throw new ArgumentException("Unknown storage area", nameof(storageArea));
        }

        public Task SaveFile(IUploadedFile file, string directoryPath) =>
            SaveFile(file, directoryPath, CancellationToken.None);

        public Task SaveFile(IUploadedFile file, string directoryPath, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(file);
            return WriteAsync(file, directoryPath, StoragePathPolicy.FileName(file.FileName), cancellationToken);
        }

        public Task<string> SaveAsync(IUploadedFile file, string storageArea) =>
            SaveAsync(file, storageArea, CancellationToken.None);

        public async Task<string> SaveAsync(IUploadedFile file, string storageArea, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(file);
            cancellationToken.ThrowIfCancellationRequested();
            var directory = DirectoryFor(storageArea);
            var extension = Path.GetExtension(StoragePathPolicy.FileName(file.FileName)).ToLowerInvariant();
            if (extension.Length > 10 || extension.Skip(1).Any(c => !char.IsAsciiLetterOrDigit(c)))
                throw new InvalidDataException("Invalid file extension");
            var name = Guid.NewGuid().ToString("N") + extension;
            await WriteAsync(file, directory, name, cancellationToken);
            return name;
        }

        private async Task WriteAsync(IUploadedFile file, string directory, string name, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var expectedLength = file.Length;
            if (expectedLength <= 0 || expectedLength > UploadLimits.MaximumBytes)
                throw new InvalidDataException("File size is outside the allowed range");
            var folder = Resolve(directory);
            Directory.CreateDirectory(folder);
            var path = Resolve(Path.GetRelativePath(_options.RootPath, Path.Combine(folder, name)));
            // Opening outside the cleanup block ensures an existing file is never deleted on a name collision.
            var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                BufferSize, FileOptions.Asynchronous);
            try
            {
                await using (output)
                {
                    await using var input = file.OpenReadStream();
                    var buffer = new byte[BufferSize];
                    long total = 0;
                    int read;
                    while ((read = await input.ReadAsync(buffer, cancellationToken)) > 0)
                    {
                        total += read;
                        if (total > expectedLength || total > UploadLimits.MaximumBytes)
                            throw new InvalidDataException("File exceeds the declared or allowed size");
                        await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                    }
                    if (total != expectedLength) throw new InvalidDataException("File length does not match its content");
                    cancellationToken.ThrowIfCancellationRequested();
                    await output.FlushAsync(cancellationToken);
                }
                cancellationToken.ThrowIfCancellationRequested();
            }
            catch (Exception operationError)
            {
                try { File.Delete(path); }
                catch (Exception cleanupError) when (cleanupError is IOException or UnauthorizedAccessException)
                {
                    throw new FileStorageCleanupException(operationError, cleanupError);
                }
                throw;
            }
        }

        public Task DeleteAsync(string storageArea, string fileName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Delete(storageArea, fileName);
            return Task.CompletedTask;
        }

        public void Delete(string storageArea, string fileName) =>
            Delete(Path.Combine(DirectoryFor(storageArea), StoragePathPolicy.FileName(fileName)));

        public void Delete(string filePath)
        {
            var path = Resolve(filePath);
            try { File.Delete(path); }
            catch (DirectoryNotFoundException) { } // Deleting an already absent file is idempotent.
        }

        public void DeleteDirectory(string directoryPath)
        {
            var path = Resolve(directoryPath);
            // Nonrecursive deletion protects files not owned by this operation.
            if (Directory.Exists(path)) Directory.Delete(path, false);
        }

        private string Resolve(string relativePath) => StoragePathPolicy.Resolve(_options.RootPath, relativePath);
    }
}

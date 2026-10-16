using Common.Application.Files;

namespace Shop.Infrastructure.Files
{
    public sealed class LocalFileStorage : IFileStorage
    {
        private readonly string _root;
        private readonly IReadOnlyDictionary<string, string> _storageAreas;
        public LocalFileStorage(string root, IReadOnlyDictionary<string, string> storageAreas)
        {
            _root = Path.GetFullPath(root);
            _storageAreas = new Dictionary<string, string>(storageAreas, StringComparer.Ordinal);
        }

        private string DirectoryFor(string storageArea) => _storageAreas.TryGetValue(storageArea, out var path)
            ? path : throw new ArgumentException("Unknown storage area", nameof(storageArea));

        public Task SaveFile(IUploadedFile file, string directoryPath) => SaveFile(file, directoryPath, CancellationToken.None);
        public Task<string> SaveAsync(IUploadedFile file, string directoryPath) =>
            SaveAsync(file, directoryPath, CancellationToken.None);

        public async Task SaveFile(IUploadedFile file, string directoryPath, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(file);
            await Write(file, directoryPath, FileName(file.FileName), cancellationToken);
        }

        public async Task<string> SaveAsync(IUploadedFile file, string directoryPath, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(file);
            var extension = Path.GetExtension(FileName(file.FileName)).ToLowerInvariant();
            if (extension.Length > 10 || extension.Skip(1).Any(c => !char.IsAsciiLetterOrDigit(c)))
                throw new InvalidDataException("Invalid file extension");
            var name = Guid.NewGuid().ToString("N") + extension;
            await Write(file, DirectoryFor(directoryPath), name, cancellationToken);
            return name;
        }

        private async Task Write(IUploadedFile file, string directory, string name, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (file.Length <= 0 || file.Length > Common.Application.Files.UploadLimits.MaximumBytes)
                throw new InvalidDataException("File size is outside the allowed range");
            var folder = Resolve(directory);
            Directory.CreateDirectory(folder);
            var path = Resolve(Path.GetRelativePath(_root, Path.Combine(folder, name)));
            // Never overwrite an existing file. Only clean up files created by this operation.
            await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                81920, FileOptions.Asynchronous);
            try
            {
                await using var input = file.OpenReadStream();
                var buffer = new byte[81920];
                long total = 0;
                int read;
                while ((read = await input.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    total += read;
                    if (total > Common.Application.Files.UploadLimits.MaximumBytes)
                        throw new InvalidDataException("File exceeds the allowed size");
                    await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                }
                if (total != file.Length) throw new InvalidDataException("File length does not match its content");
            }
            catch
            {
                await output.DisposeAsync();
                File.Delete(path);
                throw;
            }
        }

        public Task DeleteAsync(string storageArea, string fileName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Delete(storageArea, fileName);
            return Task.CompletedTask;
        }

        public void Delete(string path, string fileName) => Delete(Path.Combine(DirectoryFor(path), FileName(fileName)));
        public void Delete(string filePath)
        {
            var path = Resolve(filePath);
            if (File.Exists(path)) File.Delete(path);
        }
        public void DeleteDirectory(string directoryPath)
        {
            var path = Resolve(directoryPath);
            // Recursive deletion is intentionally disallowed: callers must enumerate their own files explicitly.
            if (Directory.Exists(path)) Directory.Delete(path, false);
        }

        private string Resolve(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath))
                throw new ArgumentException("A relative storage path is required", nameof(relativePath));
            var path = Path.GetFullPath(Path.Combine(_root, relativePath));
            if (!path.StartsWith(_root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                    OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                throw new ArgumentException("Path escapes the storage root", nameof(relativePath));
            for (var current = path; current != null; current = Path.GetDirectoryName(current))
            {
                if ((File.Exists(current) || Directory.Exists(current)) &&
                    (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Links are not allowed in storage paths");
                if (string.Equals(current, _root, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)) break;
            }
            return path;
        }

        private static string FileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name is "." or ".." ||
                name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.Contains('/') || name.Contains('\\'))
                throw new ArgumentException("Invalid file name", nameof(name));
            return name;
        }
    }
}

namespace Shop.Infrastructure.Files
{
    public sealed class FileStorageCleanupException : IOException
    {
        public FileStorageCleanupException(Exception operationError, Exception cleanupError)
            : base("File storage failed and the incomplete file could not be removed.",
                new AggregateException(operationError, cleanupError)) { }
    }
}

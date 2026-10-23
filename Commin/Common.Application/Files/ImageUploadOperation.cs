using Common.Application.Validation;

namespace Common.Application.Files
{
    public static class ImageUploadOperation
    {
        public static async Task ExecuteImageAsync(
            IFileStorage files,
            IFileContentValidator contentValidator,
            IUploadedFile? file,
            string storageArea,
            Func<string, Task> persist,
            string? oldFileName,
            CancellationToken cancellationToken
        )
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (file == null)
                throw new InvalidCommandException("تصویر نامعتبر یا بیش از حد مجاز است");
            var isImage = await contentValidator.IsImageAsync(file, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (!isImage)
                throw new InvalidCommandException("تصویر نامعتبر یا بیش از حد مجاز است");
            var name = await files.SaveAsync(file, storageArea, cancellationToken);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                await persist(name);
            }
            catch (Exception persistenceError)
            {
                try
                {
                    await files.DeleteAsync(storageArea, name, CancellationToken.None);
                }
                catch (Exception cleanupError)
                {
                    throw new AggregateException(persistenceError, cleanupError);
                }

                throw;
            }


            if (!string.IsNullOrWhiteSpace(oldFileName) && oldFileName != name)
                await DeleteAfterSaveAsync(files, storageArea, oldFileName);
        }

        public static async Task DeleteAfterSaveAsync(IFileStorage files, string storageArea, string fileName)
        {
            try
            {
                await files.DeleteAsync(storageArea, fileName, CancellationToken.None);
            }
            catch (Exception error)
            {
                throw new FileCleanupException(error);
            }
        }
    }
}

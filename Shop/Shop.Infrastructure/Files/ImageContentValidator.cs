using System.Drawing;
using Common.Application.Files;

namespace Shop.Infrastructure.Files
{
    public sealed class ImageContentValidator : IFileContentValidator
    {
        public async Task<bool> IsImageAsync(IUploadedFile file, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(file);
            cancellationToken.ThrowIfCancellationRequested();
            if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
                throw new PlatformNotSupportedException("The configured image decoder requires Windows.");
            var expectedLength = file.Length;
            if (expectedLength <= 0 || expectedLength > UploadLimits.MaximumBytes ||
                !ImageFileNamePolicy.Allows(file.FileName)) return false;
            await using var input = file.OpenReadStream();
            using var buffer = new MemoryStream();
            var chunk = new byte[81920];
            int read;
            while ((read = await input.ReadAsync(chunk, cancellationToken)) > 0)
            {
                if (buffer.Length + read > expectedLength || buffer.Length + read > UploadLimits.MaximumBytes) return false;
                await buffer.WriteAsync(chunk.AsMemory(0, read), cancellationToken);
            }
            cancellationToken.ThrowIfCancellationRequested();
            if (buffer.Length != expectedLength) return false;
            buffer.Position = 0;
            try
            {
                using var image = Image.FromStream(buffer, false, true);
                cancellationToken.ThrowIfCancellationRequested();
                return (long)image.Width * image.Height <= 40000000;
            }
            catch (ArgumentException) { return false; }
            catch (System.Runtime.InteropServices.ExternalException) { return false; }
            catch (OutOfMemoryException) { return false; } // GDI+ uses this error for malformed images too.
        }
    }
}

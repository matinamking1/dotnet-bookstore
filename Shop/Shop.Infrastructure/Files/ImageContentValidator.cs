using System.Drawing;
using Common.Application.Files;

namespace Shop.Infrastructure.Files
{
    public sealed class ImageContentValidator : IFileContentValidator
    {
        public async Task<bool> IsImageAsync(IUploadedFile file, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
                throw new PlatformNotSupportedException("The configured image decoder requires Windows.");
            if (file.Length <= 0 || file.Length > UploadLimits.MaximumBytes ||
                !ImageFileNamePolicy.Allows(file.FileName)) return false;
            await using var input = file.OpenReadStream();
            using var buffer = new MemoryStream();
            var chunk = new byte[81920];
            int read;
            while ((read = await input.ReadAsync(chunk, cancellationToken)) > 0)
            {
                if (buffer.Length + read > UploadLimits.MaximumBytes) return false;
                await buffer.WriteAsync(chunk.AsMemory(0, read), cancellationToken);
            }
            if (buffer.Length != file.Length) return false;
            buffer.Position = 0;
            try
            {
                using var image = Image.FromStream(buffer, false, true);
                return (long)image.Width * image.Height <= 40000000;
            }
            catch (ArgumentException) { return false; }
            catch (System.Runtime.InteropServices.ExternalException) { return false; }
            catch (OutOfMemoryException) { return false; } // GDI+ uses this error for malformed images too.
        }
    }
}

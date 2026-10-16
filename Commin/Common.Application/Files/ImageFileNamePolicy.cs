namespace Common.Application.Files
{
    public static class ImageFileNamePolicy
    {
        public static bool Allows(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;
            return Path.GetExtension(fileName).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png" or ".bmp" or ".gif" or ".tif" or ".tiff";
        }
    }
}

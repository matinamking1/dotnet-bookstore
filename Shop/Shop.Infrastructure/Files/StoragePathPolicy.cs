namespace Shop.Infrastructure.Files
{
    internal static class StoragePathPolicy
    {
        public static string Resolve(string root, string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || Path.IsPathRooted(relativePath))
                throw new ArgumentException("A relative storage path is required", nameof(relativePath));
            var path = Path.GetFullPath(Path.Combine(root, relativePath));
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            var prefix = Path.EndsInDirectorySeparator(root) ? root : root + Path.DirectorySeparatorChar;
            if (string.Equals(path, root, comparison) || !path.StartsWith(prefix, comparison))
                throw new ArgumentException("Path escapes the storage root", nameof(relativePath));

            // Check ancestors too: the configured root can itself be below a link.
            for (var current = path; current != null; current = Path.GetDirectoryName(current))
            {
                if ((File.Exists(current) || Directory.Exists(current)) &&
                    (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Links are not allowed in storage paths");
            }
            return path;
        }

        public static string FileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name is "." or ".." ||
                name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.Contains('/') || name.Contains('\\') ||
                name.EndsWith('.') || name.EndsWith(' '))
                throw new ArgumentException("Invalid file name", nameof(name));
            var stem = name.Split('.')[0];
            if (OperatingSystem.IsWindows() &&
                (stem.Equals("CON", StringComparison.OrdinalIgnoreCase) || stem.Equals("PRN", StringComparison.OrdinalIgnoreCase) ||
                 stem.Equals("AUX", StringComparison.OrdinalIgnoreCase) || stem.Equals("NUL", StringComparison.OrdinalIgnoreCase) ||
                 (stem.Length == 4 && (stem.StartsWith("COM", StringComparison.OrdinalIgnoreCase) ||
                                      stem.StartsWith("LPT", StringComparison.OrdinalIgnoreCase)) &&
                  (stem[3] is >= '1' and <= '9' or '¹' or '²' or '³'))))
                throw new ArgumentException("Reserved file name", nameof(name));
            return name;
        }
    }
}

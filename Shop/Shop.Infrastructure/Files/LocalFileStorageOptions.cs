using System.Collections.ObjectModel;

namespace Shop.Infrastructure.Files
{
    public sealed class LocalFileStorageOptions
    {
        public string RootPath { get; }
        public IReadOnlyDictionary<string, string> StorageAreas { get; }

        public LocalFileStorageOptions(string rootPath, IReadOnlyDictionary<string, string> storageAreas)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(rootPath);
            ArgumentNullException.ThrowIfNull(storageAreas);
            RootPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(rootPath));
            var areas = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var (name, path) in storageAreas)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(name);
                StoragePathPolicy.Resolve(RootPath, path);
                areas.Add(name, path);
            }
            StorageAreas = new ReadOnlyDictionary<string, string>(areas);
        }

        public static LocalFileStorageOptions ForWebRoot(string contentRoot) => new(contentRoot,
            new Dictionary<string, string>
            {
                ["book-covers"] = "wwwroot/images/products",
                ["book-gallery"] = "wwwroot/images/products/gallery",
                ["banners"] = "wwwroot/images/banners",
                ["sliders"] = "wwwroot/images/sliders",
                ["listing-images"] = "wwwroot/images/listings",
                ["avatars"] = "wwwroot/images/users"
            });
    }
}

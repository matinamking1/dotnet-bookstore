using Common.Application.Files;
using Shop.Infrastructure.Files;

namespace Test.Infrastructure.Files
{
    public class LocalFileStorageTests : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), "KetabKhone_Uploads_" + Guid.NewGuid().ToString("N"));
        private LocalFileStorage Service => new(_root, new Dictionary<string, string> { ["files"] = "files" });

        [Fact]
        public async Task Logical_storage_area_is_resolved_by_the_adapter_and_unknown_areas_are_rejected()
        {
            var storage = new LocalFileStorage(_root, new Dictionary<string, string> { ["covers"] = "physical/book-covers" });
            var name = await storage.SaveAsync(new Upload("image.png", new byte[] { 1 }), "covers");
            Assert.True(File.Exists(Path.Combine(_root, "physical", "book-covers", name)));
            await Assert.ThrowsAsync<ArgumentException>(() => storage.SaveAsync(new Upload("image.png", new byte[] { 1 }), "unknown"));
            await storage.DeleteAsync("covers", name);
            Assert.False(File.Exists(Path.Combine(_root, "physical", "book-covers", name)));
        }

        [Fact]
        public async Task Saved_file_has_generated_name_and_exact_content()
        {
            var name = await Service.SaveAsync(new Upload("data.txt", new byte[] { 1, 2, 3 }), "files", default);
            Assert.Equal(".txt", Path.GetExtension(name));
            Assert.Equal(new byte[] { 1, 2, 3 }, await File.ReadAllBytesAsync(Path.Combine(_root, "files", name)));
            await Service.DeleteAsync("files", name);
            Assert.False(File.Exists(Path.Combine(_root, "files", name)));
        }

        [Theory]
        [InlineData("../outside")]
        [InlineData(".")]
        public void Storage_paths_cannot_escape_or_delete_the_root(string path)
        {
            Assert.Throws<ArgumentException>(() => Service.DeleteDirectory(path));
        }

        [Fact]
        public async Task Uploaded_file_name_cannot_traverse_directories()
        {
            await Assert.ThrowsAsync<ArgumentException>(() => Service.SaveFile(new Upload("../outside.txt", new byte[] { 1 }), "files"));
            Assert.False(Directory.Exists(_root));
        }

        [Fact]
        public async Task Existing_file_is_never_overwritten()
        {
            await Service.SaveFile(new Upload("data.txt", new byte[] { 1 }), "files");
            await Assert.ThrowsAsync<IOException>(() => Service.SaveFile(new Upload("data.txt", new byte[] { 2 }), "files"));
            Assert.Equal(new byte[] { 1 }, await File.ReadAllBytesAsync(Path.Combine(_root, "files", "data.txt")));
        }

        [Fact]
        public async Task Failed_or_canceled_upload_does_not_leave_a_partial_file()
        {
            await Assert.ThrowsAsync<InvalidDataException>(() => Service.SaveAsync(
                new Upload("data.txt", new byte[] { 1, 2, 3 }, 1), "files"));
            Assert.Empty(Directory.GetFiles(Path.Combine(_root, "files")));
            using var source = new CancellationTokenSource(); source.Cancel();
            await Assert.ThrowsAsync<OperationCanceledException>(() => Service.SaveAsync(
                new Upload("data.txt", new byte[] { 1 }), "files", source.Token));
            Assert.Empty(Directory.GetFiles(Path.Combine(_root, "files")));
        }

        [Fact]
        public async Task Deleting_a_nonempty_directory_is_not_recursive()
        {
            await Service.SaveFile(new Upload("data.txt", new byte[] { 1 }), "files");
            Assert.Throws<IOException>(() => Service.DeleteDirectory("files"));
            Assert.True(File.Exists(Path.Combine(_root, "files", "data.txt")));
        }

        [Fact]
        public async Task Cancellation_at_end_of_stream_removes_the_created_file_and_disposes_input()
        {
            using var source = new CancellationTokenSource();
            var upload = new EndOfStreamCancelUpload("data.txt", new byte[] { 1, 2, 3 }, source);
            await Assert.ThrowsAsync<OperationCanceledException>(() => Service.SaveAsync(upload, "files", source.Token));
            Assert.Empty(Directory.GetFiles(Path.Combine(_root, "files")));
            Assert.NotNull(upload.OpenedStream);
            Assert.False(upload.OpenedStream.CanRead);
        }

        [Theory]
        [InlineData("../outside")]
        [InlineData(".")]
        public void Invalid_area_configuration_is_rejected_before_creating_files(string path)
        {
            Assert.Throws<ArgumentException>(() => new LocalFileStorageOptions(_root,
                new Dictionary<string, string> { ["files"] = path }));
            Assert.False(Directory.Exists(_root));
        }

        [Theory]
        [InlineData("data.txt.")]
        [InlineData("data.txt ")]
        [InlineData("nested/data.txt")]
        public async Task Ambiguous_or_nested_file_names_are_rejected(string name)
        {
            await Assert.ThrowsAsync<ArgumentException>(() => Service.SaveAsync(new Upload(name, new byte[] { 1 }), "files"));
            Assert.False(Directory.Exists(_root));
        }

        [Fact]
        public async Task Storage_options_copy_the_area_map_and_deleting_absent_files_is_idempotent()
        {
            var areas = new Dictionary<string, string> { ["files"] = "safe" };
            var options = new LocalFileStorageOptions(_root, areas);
            areas["files"] = "../outside";
            var storage = new LocalFileStorage(options);
            var name = await storage.SaveAsync(new Upload("data.txt", new byte[] { 1 }), "files");
            Assert.True(File.Exists(Path.Combine(_root, "safe", name)));
            await storage.DeleteAsync("files", name);
            await storage.DeleteAsync("files", name);
            await storage.DeleteAsync("files", "missing.txt");
        }

        public void Dispose()
        {
            var expectedParent = Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar);
            var path = Path.GetFullPath(_root);
            var name = Path.GetFileName(path);
            if (Path.GetDirectoryName(path) != expectedParent || !name.StartsWith("KetabKhone_Uploads_", StringComparison.Ordinal)
                || !Guid.TryParseExact(name["KetabKhone_Uploads_".Length..], "N", out _))
                throw new InvalidOperationException("Unexpected test cleanup path");
            if (Directory.Exists(path)) Directory.Delete(path, true);
        }

        private sealed class Upload : IUploadedFile
        {
            private readonly byte[] _bytes;
            public Upload(string name, byte[] bytes, long? length = null)
            { FileName = name; _bytes = bytes; Length = length ?? bytes.Length; }
            public string ContentType => "application/octet-stream";
            public string ContentDisposition => string.Empty;
            public long Length { get; }
            public string Name => "file";
            public string FileName { get; }
            public Stream OpenReadStream() => new MemoryStream(_bytes);
            public void CopyTo(Stream target) => target.Write(_bytes);
            public Task CopyToAsync(Stream target, CancellationToken cancellationToken = default) =>
                target.WriteAsync(_bytes, cancellationToken).AsTask();
        }
    }
}

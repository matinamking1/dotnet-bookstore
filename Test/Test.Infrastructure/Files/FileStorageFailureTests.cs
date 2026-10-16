using Common.Application.Files;
using Shop.Infrastructure.Files;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Files
{
    public class FileStorageFailureTests : IDisposable
    {
        private readonly TemporaryDirectory _temporary = new();
        private string Root => Path.Combine(_temporary.Path, "storage");
        private LocalFileStorage Storage => new(Root, new Dictionary<string, string> { ["files"] = "files" });

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(UploadLimits.MaximumBytes + 1)]
        public async Task Invalid_metadata_size_does_not_open_a_source_or_create_a_directory(long length)
        {
            var upload = new Upload("file.txt", length, () => throw new InvalidOperationException("Must not read"));
            await Assert.ThrowsAsync<InvalidDataException>(() => Storage.SaveAsync(upload, "files"));
            Assert.False(Directory.Exists(Root));
        }

        [Fact]
        public async Task Opening_source_failure_preserves_the_error_and_removes_the_new_file()
        {
            var error = new IOException("Source unavailable");
            var upload = new Upload("file.txt", 1, () => throw error);
            var actual = await Assert.ThrowsAsync<IOException>(() => Storage.SaveAsync(upload, "files"));
            Assert.Same(error, actual);
            Assert.Empty(Directory.GetFiles(Path.Combine(Root, "files")));
        }

        [Fact]
        public async Task Reading_failure_disposes_the_source_and_removes_partial_content()
        {
            var error = new IOException("Read failed");
            var stream = new FailingStream(error);
            var upload = new Upload("file.txt", 2, () => stream);
            Assert.Same(error, await Assert.ThrowsAsync<IOException>(() => Storage.SaveAsync(upload, "files")));
            Assert.False(stream.CanRead);
            Assert.Empty(Directory.GetFiles(Path.Combine(Root, "files")));
        }

        [WindowsFact]
        public async Task Cleanup_failure_preserves_both_errors_and_never_reports_success()
        {
            var storage = Storage;
            var sourceError = new IOException("Source unavailable");
            string? created = null;
            var upload = new Upload("file.txt", 1, () =>
            {
                created = Assert.Single(Directory.GetFiles(Path.Combine(Root, "files")));
                File.SetAttributes(created, FileAttributes.ReadOnly);
                throw sourceError;
            });
            try
            {
                var error = await Assert.ThrowsAsync<FileStorageCleanupException>(() => storage.SaveAsync(upload, "files"));
                var inner = Assert.IsType<AggregateException>(error.InnerException);
                Assert.Same(sourceError, inner.InnerExceptions[0]);
                Assert.IsType<UnauthorizedAccessException>(inner.InnerExceptions[1]);
                Assert.NotNull(created);
                Assert.True(File.Exists(created));
            }
            finally { if (created != null && File.Exists(created)) File.SetAttributes(created, FileAttributes.Normal); }
        }

        [WindowsFact]
        public async Task Junction_added_after_configuration_cannot_redirect_reads_writes_or_deletes()
        {
            Directory.CreateDirectory(Root);
            var storage = Storage;
            var outside = Path.Combine(_temporary.Path, "outside");
            Directory.CreateDirectory(outside);
            var protectedFile = Path.Combine(outside, "keep.txt");
            await File.WriteAllTextAsync(protectedFile, "keep");
            _temporary.CreateJunction(Path.Combine(Root, "files"), outside);
            await Assert.ThrowsAsync<IOException>(() => storage.SaveAsync(new Upload("file.txt", 1, () => new MemoryStream(new byte[] { 1 })), "files"));
            await Assert.ThrowsAsync<IOException>(() => storage.DeleteAsync("files", "keep.txt"));
            Assert.Throws<IOException>(() => storage.DeleteDirectory("files"));
            Assert.Equal("keep", await File.ReadAllTextAsync(protectedFile));
            Assert.Single(Directory.GetFiles(outside));
        }

        [WindowsFact]
        public void Junction_above_the_configured_root_is_also_rejected()
        {
            var outside = Path.Combine(_temporary.Path, "outside");
            Directory.CreateDirectory(outside);
            var link = Path.Combine(_temporary.Path, "link");
            _temporary.CreateJunction(link, outside);
            Assert.Throws<IOException>(() => new LocalFileStorage(Path.Combine(link, "nested"),
                new Dictionary<string, string> { ["files"] = "files" }));
            Assert.False(Directory.Exists(Path.Combine(outside, "nested")));
        }

        [WindowsTheory]
        [InlineData("CON.txt")]
        [InlineData("NUL")]
        [InlineData("PRN.jpg")]
        [InlineData("AUX.txt")]
        [InlineData("COM1.txt")]
        [InlineData("LPT9.txt")]
        [InlineData("COM¹.txt")]
        public async Task Windows_reserved_file_names_are_rejected_before_io(string name)
        {
            await Assert.ThrowsAsync<ArgumentException>(() => Storage.SaveAsync(new Upload(name, 1, () => new MemoryStream(new byte[] { 1 })), "files"));
            Assert.False(Directory.Exists(Root));
        }

        [Theory]
        [InlineData("file.abcdefghijk")]
        [InlineData("file.p+ng")]
        public async Task Unbounded_or_non_ascii_extension_is_rejected(string name) =>
            await Assert.ThrowsAsync<InvalidDataException>(() => Storage.SaveAsync(new Upload(name, 1, () => new MemoryStream()), "files"));

        [Fact]
        public async Task Maximum_allowed_length_round_trips_and_canceled_delete_preserves_the_file()
        {
            var bytes = new byte[checked((int)UploadLimits.MaximumBytes)];
            bytes[0] = 1; bytes[^1] = 2;
            var storage = Storage;
            var name = await storage.SaveAsync(new Upload("file.BIN", bytes.Length, () => new MemoryStream(bytes)), "files");
            var path = Path.Combine(Root, "files", name);
            Assert.EndsWith(".bin", name);
            Assert.Equal(bytes, await File.ReadAllBytesAsync(path));
            using var canceled = new CancellationTokenSource(); canceled.Cancel();
            await Assert.ThrowsAsync<OperationCanceledException>(() => storage.DeleteAsync("files", name, canceled.Token));
            Assert.True(File.Exists(path));
            await storage.DeleteAsync("files", name);
            await storage.DeleteAsync("files", name);
            storage.DeleteDirectory("files");
            await storage.DeleteAsync("files", "absent.txt");
            Assert.False(Directory.Exists(Path.Combine(Root, "files")));
        }

        [Fact]
        public async Task Short_content_is_rejected_and_an_existing_locked_file_is_preserved()
        {
            await Assert.ThrowsAsync<InvalidDataException>(() => Storage.SaveAsync(new Upload("file.txt", 3, () => new MemoryStream(new byte[] { 1 })), "files"));
            var path = Path.Combine(Root, "files", "locked.txt");
            await File.WriteAllTextAsync(path, "existing");
            using (var held = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
                await Assert.ThrowsAsync<IOException>(() => Storage.SaveFile(new Upload("locked.txt", 1, () => new MemoryStream(new byte[] { 1 })), "files"));
            Assert.Equal("existing", await File.ReadAllTextAsync(path));
        }

        [Fact]
        public async Task Invalid_api_inputs_fail_without_creating_files()
        {
            Assert.Throws<ArgumentNullException>(() => new LocalFileStorage(null!));
            Assert.Throws<ArgumentException>(() => new LocalFileStorageOptions(" ", new Dictionary<string, string>()));
            Assert.Throws<ArgumentNullException>(() => new LocalFileStorageOptions(Root, null!));
            Assert.Throws<ArgumentException>(() => new LocalFileStorageOptions(Root, new Dictionary<string, string> { [" "] = "files" }));
            var storage = Storage;
            await Assert.ThrowsAsync<ArgumentNullException>(() => storage.SaveAsync(null!, "files"));
            await Assert.ThrowsAsync<ArgumentException>(() => storage.SaveAsync(new Upload("file.txt", 1, () => new MemoryStream()), " "));
            await Assert.ThrowsAsync<ArgumentException>(() => storage.DeleteAsync("unknown", "file.txt"));
            Assert.Throws<ArgumentException>(() => storage.Delete(Path.GetFullPath(_temporary.Path)));
            Assert.False(Directory.Exists(Root));
        }

        public void Dispose() => _temporary.Dispose();

        private sealed record Upload(string FileName, long Length, Func<Stream> Open) : IUploadedFile
        { public Stream OpenReadStream() => Open(); }

        private sealed class FailingStream : MemoryStream
        {
            private readonly IOException _error;
            private bool _read;
            public FailingStream(IOException error) => _error = error;
            public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            {
                if (_read) throw _error;
                _read = true; buffer.Span[0] = 1;
                return ValueTask.FromResult(1);
            }
        }
    }
}

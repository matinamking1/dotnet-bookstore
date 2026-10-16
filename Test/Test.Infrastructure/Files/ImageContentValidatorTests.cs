using Test.Infrastructure.Support;
using Common.Application.Files;
using Shop.Infrastructure.Files;

namespace Test.Infrastructure.Files
{
    public class ImageContentValidatorTests
    {
        private static readonly byte[] Gif = Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7");

        [WindowsFact]
        public async Task Decoder_accepts_real_image_content_and_disposes_the_source()
        {
            var file = new Upload("photo.gif", Gif);
            Assert.True(await new ImageContentValidator().IsImageAsync(file, default));
            Assert.NotNull(file.Stream);
            Assert.False(file.Stream.CanRead);
        }

        [WindowsFact]
        public async Task Image_extension_does_not_make_invalid_content_valid()
        {
            Assert.False(await new ImageContentValidator().IsImageAsync(new Upload("photo.png", new byte[] { 1, 2, 3 }), default));
        }

        [WindowsFact]
        public async Task Invalid_metadata_is_rejected_before_reading_content()
        {
            var file = new Upload("script.svg", Gif);
            Assert.False(await new ImageContentValidator().IsImageAsync(file, default));
            Assert.Null(file.Stream);
            var oversized = new Upload("image.gif", Gif, UploadLimits.MaximumBytes + 1);
            Assert.False(await new ImageContentValidator().IsImageAsync(oversized, default));
            Assert.Null(oversized.Stream);
        }

        [WindowsFact]
        public async Task Content_length_mismatch_is_rejected_and_cancellation_is_propagated()
        {
            Assert.False(await new ImageContentValidator().IsImageAsync(new Upload("photo.gif", Gif, 1), default));
            using var source = new CancellationTokenSource(); source.Cancel();
            var canceledFile = new Upload("photo.gif", Gif);
            await Assert.ThrowsAsync<OperationCanceledException>(() => new ImageContentValidator().IsImageAsync(canceledFile, source.Token));
            Assert.Null(canceledFile.Stream);
        }

        [WindowsFact]
        public async Task Cancellation_at_end_of_valid_image_stream_is_propagated()
        {
            using var source = new CancellationTokenSource();
            var file = new EndOfStreamCancelUpload("photo.gif", Gif, source);
            await Assert.ThrowsAsync<OperationCanceledException>(() => new ImageContentValidator().IsImageAsync(file, source.Token));
            Assert.NotNull(file.OpenedStream);
            Assert.False(file.OpenedStream.CanRead);
        }

        private sealed class Upload : IUploadedFile
        {
            private readonly byte[] _bytes;
            public Upload(string name, byte[] bytes, long? length = null)
            { FileName = name; _bytes = bytes; Length = length ?? bytes.Length; }
            public string FileName { get; }
            public long Length { get; }
            public MemoryStream? Stream { get; private set; }
            public Stream OpenReadStream() => Stream = new MemoryStream(_bytes);
        }
    }
}

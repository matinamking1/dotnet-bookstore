using System.Drawing;
using System.Drawing.Imaging;
using Common.Application.Files;
using Shop.Infrastructure.Files;
using Test.Infrastructure.Support;
using ImageConverter = Shop.Infrastructure.Imaging.ImageConverter;

namespace Test.Infrastructure.Files
{
    [System.Runtime.Versioning.SupportedOSPlatform("windows6.1")]
    public class ImageBoundaryTests
    {
        [WindowsTheory]
        [InlineData("png")]
        [InlineData("jpg")]
        [InlineData("jpeg")]
        [InlineData("gif")]
        [InlineData("bmp")]
        [InlineData("tif")]
        [InlineData("tiff")]
        public async Task Supported_image_formats_are_decoded_and_streams_are_closed(string extension)
        {
            var format = extension switch
            {
                "png" => ImageFormat.Png, "jpg" or "jpeg" => ImageFormat.Jpeg, "gif" => ImageFormat.Gif,
                "bmp" => ImageFormat.Bmp, _ => ImageFormat.Tiff
            };
            var upload = new Upload("image." + extension, CreateImage(2, 3, format));
            Assert.True(await new ImageContentValidator().IsImageAsync(upload, default));
            Assert.NotNull(upload.Source); Assert.False(upload.Source.CanRead);
        }

        [WindowsFact]
        public async Task Real_oversized_pixel_count_is_rejected_by_validator_and_both_conversions()
        {
            // PNG keeps the test input small; decoded pixel memory is bounded to just above the configured limit.
            var bytes = CreateImage(8001, 5000, ImageFormat.Png);
            Assert.True(bytes.LongLength < UploadLimits.MaximumBytes);
            var upload = new Upload("large.png", bytes);
            Assert.False(await new ImageContentValidator().IsImageAsync(upload, default));
            using var input = new MemoryStream(bytes);
            using var output = new MemoryStream();
            Assert.Throws<InvalidDataException>(() => ImageConverter.Compress(input, output, 75));
            input.Position = 0;
            Assert.Throws<InvalidDataException>(() => ImageConverter.Resize(input, output, 2, 2));
            Assert.Equal(0, output.Length);
        }

        [WindowsTheory]
        [InlineData(0)]
        [InlineData(75)]
        [InlineData(100)]
        public void Compression_outputs_jpeg_and_preserves_caller_stream_ownership(int quality)
        {
            using var input = new MemoryStream(CreateImage(2, 3, ImageFormat.Png));
            using var output = new MemoryStream();
            ImageConverter.Compress(input, output, quality);
            Assert.True(input.CanRead); Assert.True(output.CanWrite);
            output.Position = 0;
            using var decoded = Image.FromStream(output);
            Assert.Equal(ImageFormat.Jpeg.Guid, decoded.RawFormat.Guid);
            Assert.Equal(2, decoded.Width); Assert.Equal(3, decoded.Height);
        }

        [WindowsFact]
        public async Task Missing_short_or_failing_image_sources_are_not_accepted()
        {
            var validator = new ImageContentValidator();
            await Assert.ThrowsAsync<ArgumentNullException>(() => validator.IsImageAsync(null!, default));
            Assert.False(await validator.IsImageAsync(new Upload("empty.png", Array.Empty<byte>()), default));
            var shortSource = new Upload("short.png", new byte[] { 1 }, 10);
            Assert.False(await validator.IsImageAsync(shortSource, default));
            Assert.NotNull(shortSource.Source); Assert.False(shortSource.Source.CanRead);
            var error = new IOException("Image source unavailable");
            Assert.Same(error, await Assert.ThrowsAsync<IOException>(() => validator.IsImageAsync(new BrokenUpload(error), default)));
        }

        [WindowsTheory]
        [InlineData(-1, 2)]
        [InlineData(2, 0)]
        [InlineData(2, -1)]
        [InlineData(10000, 10000)]
        public void Invalid_output_dimensions_do_not_decode_or_write(int width, int height)
        {
            using var input = new MemoryStream(); using var output = new MemoryStream();
            Assert.Throws<ArgumentOutOfRangeException>(() => ImageConverter.Resize(input, output, width, height));
            Assert.Equal(0, output.Length);
        }

        [WindowsFact]
        public void Stream_and_quality_preconditions_leave_the_output_untouched()
        {
            using var input = new MemoryStream(); using var output = new MemoryStream();
            Assert.Throws<ArgumentNullException>(() => ImageConverter.Compress(null!, output, 75));
            Assert.Throws<ArgumentNullException>(() => ImageConverter.Compress(input, null!, 75));
            using var closed = new MemoryStream(); closed.Dispose();
            Assert.Throws<ArgumentException>(() => ImageConverter.Compress(closed, output, 75));
            Assert.Throws<ArgumentOutOfRangeException>(() => ImageConverter.Compress(input, output, -1));
            Assert.Throws<ArgumentException>(() => ImageConverter.Compress(input, output, 75)); // Malformed image.
            Assert.Equal(0, output.Length);
        }

        private static byte[] CreateImage(int width, int height, ImageFormat format)
        {
            using var image = new Bitmap(width, height);
            using var output = new MemoryStream();
            image.Save(output, format);
            return output.ToArray();
        }

        private sealed class Upload : IUploadedFile
        {
            private readonly byte[] _bytes;
            public string FileName { get; }
            public long Length { get; }
            public MemoryStream? Source { get; private set; }
            public Upload(string name, byte[] bytes, long? length = null) { FileName = name; _bytes = bytes; Length = length ?? bytes.Length; }
            public Stream OpenReadStream() => Source = new MemoryStream(_bytes);
        }

        private sealed record BrokenUpload(IOException Error) : IUploadedFile
        {
            public string FileName => "image.png";
            public long Length => 10;
            public Stream OpenReadStream() => throw Error;
        }
    }
}

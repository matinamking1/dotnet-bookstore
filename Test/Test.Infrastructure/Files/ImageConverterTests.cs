using System.Drawing;
using ImageConverter = Shop.Infrastructure.Imaging.ImageConverter;

namespace Test.Infrastructure.Files
{
    [System.Runtime.Versioning.SupportedOSPlatform("windows6.1")]
    public class ImageConverterTests
    {
        [Fact]
        public void Resizing_produces_requested_dimensions_without_closing_caller_streams()
        {
            using var input = new MemoryStream(Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7"));
            using var output = new MemoryStream();
            ImageConverter.Resize(input, output, 3, 2);
            Assert.True(input.CanRead);
            Assert.True(output.CanWrite);
            output.Position = 0;
            using var image = Image.FromStream(output);
            Assert.Equal(3, image.Width);
            Assert.Equal(2, image.Height);
        }

        [Fact]
        public void Invalid_dimensions_or_quality_are_rejected_before_processing()
        {
            using var input = new MemoryStream();
            using var output = new MemoryStream();
            Assert.Throws<ArgumentOutOfRangeException>(() => ImageConverter.Resize(input, output, 0, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => ImageConverter.Compress(input, output, 101));
            Assert.Equal(0, output.Length);
        }
    }
}

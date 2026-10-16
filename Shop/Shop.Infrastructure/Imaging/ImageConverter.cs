using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Shop.Infrastructure.Imaging
{
    // GDI+ is Windows-only. The caller owns the input and output streams.
    [System.Runtime.Versioning.SupportedOSPlatform("windows6.1")]
    public static class ImageConverter
    {
        public static void Resize(Stream input, Stream output, int width, int height, long quality = 75)
        {
            ValidateStreams(input, output);
            if (width <= 0 || (long)width * height > 40000000)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
            ValidateQuality(quality);
            using var source = Image.FromStream(input, false, true);
            ValidatePixelCount(source);
            using var resized = new Bitmap(width, height);
            using (var graphics = Graphics.FromImage(resized))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.DrawImage(source, 0, 0, width, height);
            }
            SaveJpeg(resized, output, quality);
        }

        public static void Compress(Stream input, Stream output, long quality)
        {
            ValidateStreams(input, output);
            ValidateQuality(quality);
            using var image = Image.FromStream(input, false, true);
            ValidatePixelCount(image);
            SaveJpeg(image, output, quality);
        }

        private static void ValidateStreams(Stream input, Stream output)
        {
            ArgumentNullException.ThrowIfNull(input);
            ArgumentNullException.ThrowIfNull(output);
            if (!input.CanRead) throw new ArgumentException("Input must be readable", nameof(input));
            if (!output.CanWrite) throw new ArgumentException("Output must be writable", nameof(output));
            if (ReferenceEquals(input, output)) throw new ArgumentException("Input and output must be different streams", nameof(output));
        }

        private static void ValidatePixelCount(Image image)
        {
            if ((long)image.Width * image.Height > 40000000)
                throw new InvalidDataException("Image dimensions exceed the allowed pixel count");
        }

        private static void ValidateQuality(long quality)
        {
            if (quality is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(quality));
        }

        private static void SaveJpeg(Image image, Stream output, long quality)
        {
            var codec = ImageCodecInfo.GetImageEncoders().FirstOrDefault(x => x.FormatID == ImageFormat.Jpeg.Guid)
                ?? throw new NotSupportedException("JPEG encoder is unavailable");
            using var parameters = new EncoderParameters(1);
            using var parameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
            parameters.Param[0] = parameter;
            image.Save(output, codec, parameters);
        }
    }
}

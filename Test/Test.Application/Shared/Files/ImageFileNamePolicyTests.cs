using Common.Application.Files;
using FluentAssertions;

namespace Test.Application.Shared.Files
{
    public class ImageFileNamePolicyTests
    {
        [Theory]
        [InlineData("photo.jpg")]
        [InlineData("photo.JPEG")]
        [InlineData("photo.PNG")]
        [InlineData("photo.bmp")]
        [InlineData("photo.GIF")]
        [InlineData("photo.tif")]
        [InlineData("photo.TIFF")]
        [InlineData("my.photo.jpg")]
        [InlineData("کتاب.png")]
        public void Allows_WhenExtensionSupported_ReturnsTrue(string name)
        {
            //Arrange

            //Acct
            var allowed = ImageFileNamePolicy.Allows(name);

            //Assert
            allowed.Should().BeTrue();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("photo")]
        [InlineData("photo.")]
        [InlineData("photo.jpg.exe")]
        [InlineData("photo.svg")]
        [InlineData("photo.webp")]
        [InlineData("photo.pdf")]
        [InlineData("photo.jpg ")]
        [InlineData("photo.jpg?version=1")]
        public void Allows_WhenExtensionUnsupported_ReturnsFalse(string? name)
        {
            //Arrange

            //Acct
            var allowed = ImageFileNamePolicy.Allows(name);

            //Assert
            allowed.Should().BeFalse();
        }
    }
}
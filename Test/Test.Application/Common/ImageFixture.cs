using Common.Application.Files;
using NSubstitute;

namespace Test.Application.Common
{
    internal static class ImageFixture
    {
        public static IFileContentValidator Validator(bool valid = true)
        {
            var validator = Substitute.For<IFileContentValidator>();
            validator.IsImageAsync(Arg.Any<IUploadedFile>(), Arg.Any<CancellationToken>()).Returns(valid);
            return validator;
        }

        public static IUploadedFile Create()
        {
            var bytes = Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7");
            var file = Substitute.For<IUploadedFile>();
            file.FileName.Returns("image.gif");
            file.Length.Returns(bytes.Length);
            file.OpenReadStream().Returns(_ => new MemoryStream(bytes));
            return file;
        }
    }
}

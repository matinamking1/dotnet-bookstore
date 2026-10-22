using Common.Application.Files;
using NSubstitute;

namespace Test.Application.Shared.Files.Support
{
    internal sealed class ImageUploadTestContext
    {
        public IFileStorage Files { get; } = Substitute.For<IFileStorage>();
        public IFileContentValidator Content { get; } = Substitute.For<IFileContentValidator>();
        public IUploadedFile File { get; } = Substitute.For<IUploadedFile>();
        public Func<string, Task> Persist { get; } = Substitute.For<Func<string, Task>>();
        public const string Area = "test-images";
        public const string NewName = "new.jpg";

        public ImageUploadTestContext()
        {
            Content.IsImageAsync(File, Arg.Any<CancellationToken>()).Returns(true);
            Files.SaveAsync(File, Area, Arg.Any<CancellationToken>()).Returns(NewName);
            Persist(Arg.Any<string>()).Returns(Task.CompletedTask);
        }

        public Task Execute(CancellationToken token = default, string? oldName = "old.jpg") =>
            ImageUploadOperation.ExecuteImageAsync(Files, Content, File, Area, Persist, oldName, token);
    }
}
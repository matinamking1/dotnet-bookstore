namespace Common.Application.Files
{
    public interface IFileContentValidator
    {
        public Task<bool> IsImageAsync(IUploadedFile file, CancellationToken cancellationToken);
    }
}
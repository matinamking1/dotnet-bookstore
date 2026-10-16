namespace Common.Application.Files
{
    public interface IFileContentValidator
    {
        Task<bool> IsImageAsync(IUploadedFile file, CancellationToken cancellationToken);
    }
}

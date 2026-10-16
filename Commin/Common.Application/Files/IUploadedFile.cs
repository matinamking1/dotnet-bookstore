namespace Common.Application.Files
{
    // A use-case input contract; no dependency on HTTP, disk paths or a storage provider.
    public interface IUploadedFile
    {
        string FileName { get; }
        long Length { get; }
        Stream OpenReadStream();
    }
}

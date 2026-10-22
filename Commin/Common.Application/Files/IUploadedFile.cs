namespace Common.Application.Files
{
    public interface IUploadedFile
    {
        string FileName { get; }
        long Length { get; }
        Stream OpenReadStream();
    }
}
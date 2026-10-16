using Common.Application.Files;
using Microsoft.AspNetCore.Http;

namespace Shop.Presentation.Facade.Files
{
    public sealed class FormFileAdapter : IUploadedFile
    {
        private readonly IFormFile _file;
        public FormFileAdapter(IFormFile file) => _file = file ?? throw new ArgumentNullException(nameof(file));
        public string FileName => _file.FileName;
        public long Length => _file.Length;
        public Stream OpenReadStream() => _file.OpenReadStream();
    }
}

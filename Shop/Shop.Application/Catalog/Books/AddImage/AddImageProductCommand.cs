using Common.Application;
using Common.Application.Files;

namespace Shop.Application.Catalog.Books.AddImage
{
    public record AddImageProductCommand : IBaseCommand
    {
        public long BookId { get; set; }
        public IUploadedFile? ImageName { get; set; }
        public int Sequence { get; set; }
    }
}
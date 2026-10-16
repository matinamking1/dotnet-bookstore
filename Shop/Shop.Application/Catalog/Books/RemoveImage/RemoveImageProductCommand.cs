using Common.Application;

namespace Shop.Application.Catalog.Books.RemoveImage
{
    public record RemoveImageProductCommand : IBaseCommand
    {
        public long BookId { get; set; }
        public long BookImageId { get; set; }
    }
}
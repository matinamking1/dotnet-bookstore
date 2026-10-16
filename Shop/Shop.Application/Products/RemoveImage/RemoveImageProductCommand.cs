using Common.Application;

namespace Shop.Application.Products.RemoveImage
{
    public record RemoveImageProductCommand : IBaseCommand
    {
        public long BookId { get; set; }
        public long BookImageId { get; set; }
    }
}
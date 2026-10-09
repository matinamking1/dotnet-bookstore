using Common.Application;

namespace Shop.Application.Products.RemoveImage
{
    public record RemoveImageProductCommand : IBaseCommand
    {
        public long ProductId { get; set; }
        public long ProductImageId { get; set; }
    }
}
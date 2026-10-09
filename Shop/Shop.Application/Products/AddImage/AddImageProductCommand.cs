using Common.Application;
using Microsoft.AspNetCore.Http;

namespace Shop.Application.Products.AddImage
{
    public record AddImageProductCommand : IBaseCommand
    {
        public long ProductId { get; set; }
        public IFormFile ImageName { get; set; }
        public int Sequence { get; set; }
    }
}
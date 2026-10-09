using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.Repository;

namespace Shop.Application.Products.AddImage
{
    public class AddImageProductCommandHandler : IBaseCommandHandler<AddImageProductCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly ILocalFileService _localFileService;

        public AddImageProductCommandHandler(IProductRepository productRepository, ILocalFileService localFileService)
        {
            _productRepository = productRepository;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(AddImageProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetTracking(request.ProductId);

            if (product == null)
            {
                return OperationResult.NotFound();
            }

            var imageName =
                await _localFileService.SaveFileAndGenerateName(request.ImageName, Directories.ProductGalleryImages);

            var productImage = new ProductImage(imageName, request.Sequence);

            product.AddImage(productImage);

            await _productRepository.Save();

            return OperationResult.Success();
        }
    }
}
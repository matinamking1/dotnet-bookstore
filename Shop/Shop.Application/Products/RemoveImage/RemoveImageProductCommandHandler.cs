using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.ProductAgg.Repository;

namespace Shop.Application.Products.RemoveImage
{
    public class RemoveImageProductCommandHandler : IBaseCommandHandler<RemoveImageProductCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly ILocalFileService _localLocalFileService;

        public RemoveImageProductCommandHandler(IProductRepository productRepository,
            ILocalFileService localLocalFileService)
        {
            _productRepository = productRepository;
            _localLocalFileService = localLocalFileService;
        }

        public async Task<OperationResult> Handle(RemoveImageProductCommand request,
            CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetTracking(request.ProductId);

            if (product == null)
            {
                return OperationResult.NotFound();
            }

            var oldProductImage = product.RemoveImage(request.ProductImageId);

            await _productRepository.Save();

            _localLocalFileService.DeleteFile(Directories.ProductGalleryImages, oldProductImage);

            return OperationResult.Success();
        }
    }
}
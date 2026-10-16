using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.Catalog.Books.Repository;

namespace Shop.Application.Products.RemoveImage
{
    public class RemoveImageProductCommandHandler : IBaseCommandHandler<RemoveImageProductCommand>
    {
        private readonly IBookRepository _productRepository;
        private readonly ILocalFileService _localLocalFileService;

        public RemoveImageProductCommandHandler(IBookRepository productRepository,
            ILocalFileService localLocalFileService)
        {
            _productRepository = productRepository;
            _localLocalFileService = localLocalFileService;
        }

        public async Task<OperationResult> Handle(RemoveImageProductCommand request,
            CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetTracking(request.BookId);

            if (product == null)
            {
                return OperationResult.NotFound();
            }

            var oldBookImage = product.RemoveImage(request.BookImageId);

            await _productRepository.Save();

            _localLocalFileService.DeleteFile(Directories.ProductGalleryImages, oldBookImage);

            return OperationResult.Success();
        }
    }
}
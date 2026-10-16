using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;

namespace Shop.Application.Products.AddImage
{
    public class AddImageProductCommandHandler : IBaseCommandHandler<AddImageProductCommand>
    {
        private readonly IBookRepository _productRepository;
        private readonly ILocalFileService _localFileService;

        public AddImageProductCommandHandler(IBookRepository productRepository, ILocalFileService localFileService)
        {
            _productRepository = productRepository;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(AddImageProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetTracking(request.BookId);

            if (product == null)
            {
                return OperationResult.NotFound();
            }

            var imageName =
                await _localFileService.SaveFileAndGenerateName(request.ImageName, Directories.ProductGalleryImages);

            var productImage = new BookImage(imageName, request.Sequence);

            product.AddImage(productImage);

            await _productRepository.Save();

            return OperationResult.Success();
        }
    }
}
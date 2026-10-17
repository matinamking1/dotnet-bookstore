using Common.Application;
using Common.Application.Files;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books.Repository;

namespace Shop.Application.Catalog.Books.RemoveImage
{
    public class RemoveImageProductCommandHandler : IBaseCommandHandler<RemoveImageProductCommand>
    {
        private readonly IBookRepository _productRepository;
        private readonly IFileStorage _fileStorage;

        public RemoveImageProductCommandHandler(IBookRepository productRepository,
            IFileStorage fileStorage)
        {
            _productRepository = productRepository;
            _fileStorage = fileStorage;
        }

        public async Task<OperationResult> Handle(RemoveImageProductCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var product = await _productRepository.GetTracking(request.BookId, cancellationToken);

            if (product == null)
            {
                return OperationResult.NotFound();
            }

            var oldBookImage = product.RemoveImage(request.BookImageId);

            cancellationToken.ThrowIfCancellationRequested();

            await _productRepository.Save(cancellationToken);

            await Common.Application.Files.ImageUploadOperation.DeleteAfterSaveAsync(_fileStorage, StorageAreas.BookGallery, oldBookImage);

            return OperationResult.Success();
        }
    }
}

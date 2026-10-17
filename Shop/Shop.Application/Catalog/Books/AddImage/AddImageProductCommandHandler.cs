using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;

namespace Shop.Application.Catalog.Books.AddImage
{
    public class AddImageProductCommandHandler : IBaseCommandHandler<AddImageProductCommand>
    {
        private readonly IBookRepository _productRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public AddImageProductCommandHandler(IBookRepository productRepository, IFileStorage fileStorage, IFileContentValidator fileContentValidator)
        {
            _productRepository = productRepository;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(AddImageProductCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var product = await _productRepository.GetTracking(request.BookId, cancellationToken);
            if (product == null) return OperationResult.NotFound();
            await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.ImageName, StorageAreas.BookGallery,
                async name =>
                {
                    product.AddImage(new BookImage(name, request.Sequence));
                    cancellationToken.ThrowIfCancellationRequested();
                    await _productRepository.Save(cancellationToken);
                }, null, cancellationToken);
            return OperationResult.Success();
        }
    }
}

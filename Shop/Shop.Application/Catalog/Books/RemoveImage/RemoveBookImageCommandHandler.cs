using Common.Application;
using Common.Application.Files;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books.Repository;

namespace Shop.Application.Catalog.Books.RemoveImage
{
    public class RemoveBookImageCommandHandler : IBaseCommandHandler<RemoveBookImageCommand>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IFileStorage _fileStorage;

        public RemoveBookImageCommandHandler(IBookRepository bookRepository,
            IFileStorage fileStorage)
        {
            _bookRepository = bookRepository;
            _fileStorage = fileStorage;
        }

        public async Task<OperationResult> Handle(RemoveBookImageCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var book = await _bookRepository.GetTracking(request.BookId, cancellationToken);

            if (book == null)
            {
                return OperationResult.NotFound();
            }

            cancellationToken.ThrowIfCancellationRequested();
            var oldBookImage = book.RemoveImage(request.BookImageId);

            cancellationToken.ThrowIfCancellationRequested();

            await _bookRepository.Save(cancellationToken);

            await Common.Application.Files.ImageUploadOperation.DeleteAfterSaveAsync(_fileStorage,
                StorageAreas.BookGallery, oldBookImage);

            return OperationResult.Success();
        }
    }
}
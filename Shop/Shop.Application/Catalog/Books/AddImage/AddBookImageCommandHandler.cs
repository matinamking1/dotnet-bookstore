using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;

namespace Shop.Application.Catalog.Books.AddImage
{
    public class AddBookImageCommandHandler : IBaseCommandHandler<AddBookImageCommand>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public AddBookImageCommandHandler(IBookRepository bookRepository, IFileStorage fileStorage,
            IFileContentValidator fileContentValidator)
        {
            _bookRepository = bookRepository;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(AddBookImageCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var book = await _bookRepository.GetTracking(request.BookId, cancellationToken);
            if (book == null) return OperationResult.NotFound();

            cancellationToken.ThrowIfCancellationRequested();
            await ImageUploadOperation.ExecuteImageAsync(
                _fileStorage,
                _fileContentValidator,
                request.ImageName,
                StorageAreas.BookGallery,
                async name =>
                {
                    book.AddImage(new BookImage(name, request.Sequence));
                    cancellationToken.ThrowIfCancellationRequested();
                    await _bookRepository.Save(cancellationToken);
                },
                null,
                cancellationToken
            );

            return OperationResult.Success();
        }
    }
}
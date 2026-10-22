using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Authors.Repository;
using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;

namespace Shop.Application.Catalog.Books.Edit
{
    public class EditBookCommandHandler : IBaseCommandHandler<EditBookCommand>
    {
        private readonly IAuthorRepository _authors;
        private readonly IBookRepository _bookRepository;
        private readonly IBookDomainService _bookDomainService;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public EditBookCommandHandler(IBookRepository bookRepository,
            IBookDomainService bookDomainService, IFileStorage fileStorage, IFileContentValidator fileContentValidator,
            IAuthorRepository authors)
        {
            _authors = authors;
            _bookRepository = bookRepository;
            _bookDomainService = bookDomainService;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(EditBookCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!await _authors.AllExistAsync(request.AuthorIds, cancellationToken))
                return OperationResult.Error("نویسنده انتخاب‌شده وجود ندارد");
            var book = await _bookRepository.GetTracking(request.BookId, cancellationToken);
            if (book == null) return OperationResult.NotFound();
            cancellationToken.ThrowIfCancellationRequested();
            var specifications = request.Specifications.Select(x => new BookSpecification(x.Key, x.Value)).ToList();
            book.Edit(_bookDomainService, request.Title, request.Description, request.CategoryId,
                request.SubCategoryId, request.SecondarySubCategoryId, new Slug(request.Slug), request.SeoData);
            book.SetSpecification(specifications);
            book.SetAuthors(request.AuthorIds);
            if (request.ImageName == null)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await _bookRepository.Save(cancellationToken);
            }
            else
            {
                var oldImage = book.ImageName;
                await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.ImageName,
                    StorageAreas.BookCovers,
                    async name =>
                    {
                        book.SetBookImage(name);
                        cancellationToken.ThrowIfCancellationRequested();
                        await _bookRepository.Save(cancellationToken);
                    }, oldImage, cancellationToken);
            }

            return OperationResult.Success();
        }
    }
}
using Shop.Domain.Shared.ValueObject;
using Shop.Domain.Catalog.Authors.Repository;
using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;

namespace Shop.Application.Catalog.Books.Create
{
    public class CreateBookCommandHandler : IBaseCommandHandler<CreateBookCommand>
    {
        private readonly IAuthorRepository _authors;
        private readonly IBookRepository _bookRepository;
        private readonly IBookDomainService _bookDomainService;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public CreateBookCommandHandler(IBookRepository bookRepository,
            IBookDomainService bookDomainService, IFileStorage fileStorage, IFileContentValidator fileContentValidator,
            IAuthorRepository authors)
        {
            _authors = authors;
            _bookRepository = bookRepository;
            _bookDomainService = bookDomainService;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!await _authors.AllExistAsync(request.AuthorIds, cancellationToken))
                return OperationResult.Error("نویسنده انتخاب‌شده وجود ندارد");
            cancellationToken.ThrowIfCancellationRequested();
            var book = new Book(_bookDomainService, request.Title, "pending.jpg", request.Description,
                request.CategoryId, request.SubCategoryId, request.SecondarySubCategoryId, new Slug(request.Slug),
                request.SeoData);
            book.SetSpecification(request.Specifications.Select(x => new BookSpecification(x.Key, x.Value)).ToList());
            book.SetAuthors(request.AuthorIds);
            await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.ImageName,
                StorageAreas.BookCovers,
                async name =>
                {
                    book.SetBookImage(name);
                    await _bookRepository.AddAsync(book, cancellationToken);
                    cancellationToken.ThrowIfCancellationRequested();
                    await _bookRepository.Save(cancellationToken);
                }, null, cancellationToken);
            return OperationResult.Success();
        }
    }
}
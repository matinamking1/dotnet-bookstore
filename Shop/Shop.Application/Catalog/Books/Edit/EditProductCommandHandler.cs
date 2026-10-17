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
    public class EditProductCommandHandler : IBaseCommandHandler<EditProductCommand>
    {
        private readonly IAuthorRepository _authors;
        private readonly IBookRepository _productRepository;
        private readonly IBookDomainService _productDomainService;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public EditProductCommandHandler(IBookRepository productRepository,
            IBookDomainService productDomainService, IFileStorage fileStorage, IFileContentValidator fileContentValidator, IAuthorRepository authors)
        {
            _authors = authors;
            _productRepository = productRepository;
            _productDomainService = productDomainService;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(EditProductCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!await _authors.AllExistAsync(request.AuthorIds, cancellationToken))
                return OperationResult.Error("نویسنده انتخاب‌شده وجود ندارد");
            var product = await _productRepository.GetTracking(request.BookId, cancellationToken);
            if (product == null) return OperationResult.NotFound();
            var specifications = request.BookSpecification.Select(x => new BookSpecification(x.Key, x.Value)).ToList();
            product.Edit(_productDomainService, request.Title, request.Description, request.CategoryId,
                request.SubCategoryId, request.SecondarySubCategoryId, new Slug(request.Slug), request.SeoData);
            product.SetSpecification(specifications);
            product.SetAuthors(request.AuthorIds);
            if (request.ImageName == null) { cancellationToken.ThrowIfCancellationRequested(); await _productRepository.Save(cancellationToken); }
            else
            {
                var oldImage = product.ImageName;
                await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.ImageName, StorageAreas.BookCovers,
                    async name => { product.SetBookImage(name); cancellationToken.ThrowIfCancellationRequested(); await _productRepository.Save(cancellationToken); }, oldImage, cancellationToken);
            }
            return OperationResult.Success();
        }
    }
}

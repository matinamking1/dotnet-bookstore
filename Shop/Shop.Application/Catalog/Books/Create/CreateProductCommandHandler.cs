using Common.Application.Files;
using Common.Application;
using Shop.Application.Shared.Files;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;

namespace Shop.Application.Catalog.Books.Create
{
    public class CreateProductCommandHandler : IBaseCommandHandler<CreateProductCommand>
    {
        private readonly IBookRepository _productRepository;
        private readonly IBookDomainService _productDomainService;
        private readonly IFileStorage _fileStorage;
        private readonly IFileContentValidator _fileContentValidator;

        public CreateProductCommandHandler(IBookRepository productRepository,
            IBookDomainService productDomainService, IFileStorage fileStorage, IFileContentValidator fileContentValidator)
        {
            _productRepository = productRepository;
            _productDomainService = productDomainService;
            _fileStorage = fileStorage;
            _fileContentValidator = fileContentValidator;
        }

        public async Task<OperationResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var product = new Book(_productDomainService, request.Title, "pending.jpg", request.Description,
                request.CategoryId, request.SubCategoryId, request.SecondarySubCategoryId, request.Slug, request.SeoData);
            product.SetSpecification(request.BookSpecification.Select(x => new BookSpecification(x.Key, x.Value)).ToList());
            product.SetAuthors(request.Authors);
            await ImageUploadOperation.ExecuteImageAsync(_fileStorage, _fileContentValidator, request.ImageName, StorageAreas.BookCovers,
                async name =>
                {
                    product.SetBookImage(name);
                    await _productRepository.AddAsync(product);
                    cancellationToken.ThrowIfCancellationRequested();
                    await _productRepository.Save();
                }, null, cancellationToken);
            return OperationResult.Success();
        }
    }
}

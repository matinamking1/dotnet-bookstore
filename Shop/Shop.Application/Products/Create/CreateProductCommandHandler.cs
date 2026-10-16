using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;

namespace Shop.Application.Products.Create
{
    public class CreateProductCommandHandler : IBaseCommandHandler<CreateProductCommand>
    {
        private readonly IBookRepository _productRepository;
        private readonly IBookDomainService _productDomainService;
        private readonly ILocalFileService _localFileService;

        public CreateProductCommandHandler(IBookRepository productRepository,
            IBookDomainService productDomainService, ILocalFileService localFileService)
        {
            _productRepository = productRepository;
            _productDomainService = productDomainService;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var imageName =
                await _localFileService.SaveFileAndGenerateName(request.ImageName, Directories.BookImages);

            var product = new Book(
                _productDomainService,
                request.Title,
                imageName,
                request.Description,
                request.CategoryId,
                request.SubCategoryId,
                request.SecondarySubCategoryId,
                request.Slug,
                request.SeoData
            );

            await _productRepository.AddAsync(product);

            var productSpecification = new List<BookSpecification>();
            request.BookSpecification.ToList().ForEach(specification =>
            {
                productSpecification.Add(new BookSpecification(specification.Key, specification.Value));
            });

            product.SetSpecification(productSpecification);
            product.SetAuthors(request.Authors);

            await _productRepository.Save();

            return OperationResult.Success();
        }
    }
}
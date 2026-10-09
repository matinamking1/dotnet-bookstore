using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.Repository;
using Shop.Domain.ProductAgg.Services;

namespace Shop.Application.Products.Create
{
    public class CreateProductCommandHandler : IBaseCommandHandler<CreateProductCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductDomainService _productDomainService;
        private readonly ILocalFileService _localFileService;

        public CreateProductCommandHandler(IProductRepository productRepository,
            IProductDomainService productDomainService, ILocalFileService localFileService)
        {
            _productRepository = productRepository;
            _productDomainService = productDomainService;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var imageName =
                await _localFileService.SaveFileAndGenerateName(request.ImageName, Directories.ProductImages);

            var product = new Product(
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

            var productSpecification = new List<ProductSpecification>();
            request.ProductSpecification.ToList().ForEach(specification =>
            {
                productSpecification.Add(new ProductSpecification(specification.Key, specification.Value));
            });

            product.SetSpecification(productSpecification);

            await _productRepository.Save();

            return OperationResult.Success();
        }
    }
}
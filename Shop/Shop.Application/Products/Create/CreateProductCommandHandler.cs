using Common.Application;
using Common.Application.FileUtil.Interfaces;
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
            var imageName = "";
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
        }
    }
}
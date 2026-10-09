using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Microsoft.AspNetCore.Http;
using Shop.Application._Utilities;
using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.Repository;
using Shop.Domain.ProductAgg.Services;

namespace Shop.Application.Products.Edit
{
    public class EditProductCommandHandler : IBaseCommandHandler<EditProductCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductDomainService _productDomainService;
        private readonly ILocalFileService _localFileService;

        public EditProductCommandHandler(IProductRepository productRepository,
            IProductDomainService productDomainService, ILocalFileService localFileService)
        {
            _productRepository = productRepository;
            _productDomainService = productDomainService;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(EditProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetTracking(request.ProductId);

            if (product == null)
            {
                return OperationResult.NotFound();
            }

            product.Edit(
                _productDomainService,
                request.Title,
                request.Description,
                request.CategoryId,
                request.SubCategoryId,
                request.SecondarySubCategoryId,
                request.Slug,
                request.SeoData
            );

            var oldImageName = product.ImageName;

            if (request.ImageName != null)
            {
                var imageName = await _localFileService.SaveFileAndGenerateName(request.ImageName,
                    Directories.ProductImages);

                product.SetProductImage(imageName);
            }

            var productSpecification = new List<ProductSpecification>();

            request.ProductSpecification.ToList().ForEach(specification =>
            {
                productSpecification.Add(new ProductSpecification(specification.Key, specification.Value));
            });

            product.SetSpecification(productSpecification);

            await _productRepository.Save();

            RemoveOldImage(request.ImageName, oldImageName);

            return OperationResult.Success();
        }

        private void RemoveOldImage(IFormFile formFile, string oldImageName)
        {
            if (formFile != null)
            {
                _localFileService.DeleteFile(Directories.ProductImages, oldImageName);
            }
        }
    }
}
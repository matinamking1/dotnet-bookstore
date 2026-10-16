using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Microsoft.AspNetCore.Http;
using Shop.Application._Utilities;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;

namespace Shop.Application.Products.Edit
{
    public class EditProductCommandHandler : IBaseCommandHandler<EditProductCommand>
    {
        private readonly IBookRepository _productRepository;
        private readonly IBookDomainService _productDomainService;
        private readonly ILocalFileService _localFileService;

        public EditProductCommandHandler(IBookRepository productRepository,
            IBookDomainService productDomainService, ILocalFileService localFileService)
        {
            _productRepository = productRepository;
            _productDomainService = productDomainService;
            _localFileService = localFileService;
        }

        public async Task<OperationResult> Handle(EditProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetTracking(request.BookId);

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
                    Directories.BookImages);

                product.SetBookImage(imageName);
            }

            var productSpecification = new List<BookSpecification>();

            request.BookSpecification.ToList().ForEach(specification =>
            {
                productSpecification.Add(new BookSpecification(specification.Key, specification.Value));
            });

            product.SetSpecification(productSpecification);
            product.SetAuthors(request.Authors);

            await _productRepository.Save();

            RemoveOldImage(request.ImageName, oldImageName);

            return OperationResult.Success();
        }

        private void RemoveOldImage(IFormFile? formFile, string oldImageName)
        {
            if (formFile != null)
            {
                _localFileService.DeleteFile(Directories.BookImages, oldImageName);
            }
        }
    }
}
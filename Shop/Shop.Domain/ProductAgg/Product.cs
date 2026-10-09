using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Utils;
using Common.Domain.ValueObjects;
using Shop.Domain.ProductAgg.Services;

namespace Shop.Domain.ProductAgg
{
    public class Product : AggregateRoot
    {
        private string _title;

        public string Title
        {
            get => _title;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Title));

                _title = value;
            }
        }

        private string _imageName;

        public string ImageName
        {
            get => _imageName;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(ImageName));

                _imageName = value;
            }
        }

        private string _description;

        public string Description
        {
            get => _description;
            private set
            {
                NullOrEmptyDomainException.CheckString(value, nameof(Description));

                _description = value;
            }
        }

        public long CategoryId { get; private set; }
        public long SubCategoryId { get; private set; }
        public long SecondarySubCategoryId { get; private set; }

        private string? _slug;

        public string? Slug
        {
            get => _slug;
            private set
            {
                SlugGuard(value);
                _slug = value?.ToSlug();
            }
        }

        public SeoData SeoData { get; private set; }
        private readonly List<ProductImage> _productImages = new();
        private List<ProductSpecification> _productSpecification = new();
        public IReadOnlyList<ProductImage> ProductImages => _productImages;
        public IReadOnlyList<ProductSpecification> ProductSpecifications => _productSpecification;

        private Product()
        {
        }

        public Product(IProductDomainService domainService, string title, string imageName, string description,
            long categoryId, long subCategoryId,
            long secondarySubCategoryId, string slug, SeoData seoData)
        {
            Slug = slug;
            SlugGuardForCreate(Slug, domainService);
            Title = title;
            ImageName = imageName;
            Description = description;
            CategoryId = categoryId;
            SubCategoryId = subCategoryId;
            SecondarySubCategoryId = secondarySubCategoryId;
            SeoData = seoData;
        }

        public void Edit(IProductDomainService domainService, string title, string description,
            long categoryId, long subCategoryId,
            long secondarySubCategoryId, string slug, SeoData seoData)
        {
            Slug = slug;
            SlugGuardForEdit(Slug, domainService);
            Title = title;
            Description = description;
            CategoryId = categoryId;
            SubCategoryId = subCategoryId;
            SecondarySubCategoryId = secondarySubCategoryId;
            SeoData = seoData;
        }

        public void SetProductImage(string imageName)
        {
            if (ImageName == null)
            {
                return;
            }

            ImageName = imageName;
        }

        public void AddImage(ProductImage productImage)
        {
            productImage.ProductId = Id;
            _productImages.Add(productImage);
        }

        public string RemoveImage(long id)
        {
            if (ProductImages.Count == 0)
            {
                throw new InvalidDomainException("امکان حذف عکس وجود ندارد");
            }

            var productImage = _productImages.FirstOrDefault(x => x.Id == id);

            if (productImage == null)
            {
                throw new InvalidDomainException("عکس وجود ندارد");
            }

            var oldProductImageName = productImage.ImageName;

            _productImages.Remove(productImage);

            return oldProductImageName;
        }

        public void SetSpecification(List<ProductSpecification> productSpecifications)
        {
            productSpecifications.ForEach(x => x.ProductId = Id);
            _productSpecification = productSpecifications;
        }

        private void SlugGuard(string slug)
        {
            NullOrEmptyDomainException.CheckString(slug, nameof(Slug));
        }

        private void SlugGuardForCreate(string slug, IProductDomainService domainService)
        {
            SlugGuard(slug);

            if (domainService.SlugIsExist(slug))
            {
                throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
            }
        }

        private void SlugGuardForEdit(string slug, IProductDomainService domainService)
        {
            SlugGuard(slug);

            if (slug != Slug)
            {
                if (domainService.SlugIsExist(slug))
                {
                    throw new SlugIsDuplicateDomainException("اسلاگ تکراری است");
                }
            }
        }
    }
}
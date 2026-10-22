using Shop.Domain.Shared.ValueObject;
using Common.Application;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Catalog.Categories.Services;

namespace Shop.Application.Catalog.Categories.CreateChild
{
    public class CreateChildCategoryCommandHandler : IBaseCommandHandler<CreateChildCategoryCommand>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICategoryDomainService _categoryDomainService;

        public CreateChildCategoryCommandHandler(ICategoryRepository categoryRepository,
            ICategoryDomainService categoryDomainService)
        {
            _categoryRepository = categoryRepository;
            _categoryDomainService = categoryDomainService;
        }

        public async Task<OperationResult> Handle(CreateChildCategoryCommand request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var category = await _categoryRepository.GetTracking(request.Id, cancellationToken);

            if (category == null)
                return OperationResult.NotFound();

            cancellationToken.ThrowIfCancellationRequested();
            category.AddChild(request.Title, new Slug(request.Slug),
                request.SeoData ??
                throw new Common.Application.Validation.InvalidCommandException("SEO نباید null باشد"),
                _categoryDomainService);

            cancellationToken.ThrowIfCancellationRequested();

            await _categoryRepository.Save(cancellationToken);

            return OperationResult.Success();
        }
    }
}
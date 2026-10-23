using Common.Application;
using MediatR;
using Shop.Application.Catalog.Categories.Create;
using Shop.Application.Catalog.Categories.CreateChild;
using Shop.Application.Catalog.Categories.Edit;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Catalog.Categories.Requests;
using Shop.Presentation.Facade.Security;
using Shop.Query.Catalog.Categories.Children.Index;
using Shop.Query.Catalog.Categories.Index;
using Shop.Query.Catalog.Categories.Shared.DTOs;
using Shop.Query.Catalog.Categories.Show;

namespace Shop.Presentation.Facade.Catalog.Categories
{
    internal sealed class CategoryFacade : ICategoryFacade
    {
        private readonly ISender _sender;
        private readonly ICurrentActor _actor;
        public CategoryFacade(ISender sender, ICurrentActor actor)
        {
            _sender = sender;
            _actor = actor;
        }

        public async Task<OperationResult> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateCategoryCommand(request.Title, request.Slug, request.SeoData?.ToDomain()), cancellationToken);
        }

        public async Task<OperationResult> CreateChildCategoryAsync(long id, CreateChildCategoryRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new CreateChildCategoryCommand(id, request.Title, request.Slug, request.SeoData?.ToDomain()), cancellationToken);
        }

        public async Task<OperationResult> EditCategoryAsync(long id, EditCategoryRequest request, CancellationToken cancellationToken)
        {
            _actor.RequirePermission(Permission.ManageCatalog);
            ArgumentNullException.ThrowIfNull(request);
            return await _sender.Send(new EditCategoryCommand(id, request.Title, request.Slug, request.SeoData?.ToDomain()), cancellationToken);
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync(int page, int take, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetCategoriesQuery(page, take), cancellationToken);
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(long categoryId, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetCategoryByIdQuery { CategoryId = categoryId }, cancellationToken);
        }

        public async Task<List<ChildCategoryDto>> GetChildCategoriesAsync(int page, int take, long parentId, CancellationToken cancellationToken)
        {
            return await _sender.Send(new GetChildCategoriesQuery { Page = page, Take = take, ParentId = parentId }, cancellationToken);
        }

    }
}

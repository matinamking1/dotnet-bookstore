using Common.Application;
using Shop.Presentation.Facade.Catalog.Categories.Requests;
using Shop.Query.Catalog.Categories.Shared.DTOs;

namespace Shop.Presentation.Facade.Catalog.Categories
{
    public interface ICategoryFacade
    {
        Task<OperationResult> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken);
        Task<OperationResult> CreateChildCategoryAsync(long id, CreateChildCategoryRequest request, CancellationToken cancellationToken);
        Task<OperationResult> EditCategoryAsync(long id, EditCategoryRequest request, CancellationToken cancellationToken);
        Task<List<CategoryDto>> GetCategoriesAsync(int page, int take, CancellationToken cancellationToken);
        Task<CategoryDto?> GetCategoryByIdAsync(long categoryId, CancellationToken cancellationToken);
        Task<List<ChildCategoryDto>> GetChildCategoriesAsync(int page, int take, long parentId, CancellationToken cancellationToken);
    }
}

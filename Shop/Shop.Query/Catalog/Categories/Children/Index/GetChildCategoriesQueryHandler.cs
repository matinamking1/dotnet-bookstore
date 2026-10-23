using Shop.Query.Catalog.Categories.Shared.DTOs;
using Shop.Query.Catalog.Categories.Shared.Mappers;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Query.Catalog.Categories.Children.Index
{
    public sealed class GetChildCategoriesQueryHandler : IQueryHandler<GetChildCategoriesQuery, List<ChildCategoryDto>>
    {
        private readonly ShopContext _shopContext;

        public GetChildCategoriesQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<List<ChildCategoryDto>> Handle(GetChildCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            Shop.Query.Shared.QueryInput.Id(request.ParentId);
            var skip = Common.Query.Pagination.PageRequest.CalculateOffset(request.Page, request.Take);
            cancellationToken.ThrowIfCancellationRequested();
            var childCategories = await _shopContext.Categories
                .Where(x => x.ParentId == request.ParentId)
                .OrderBy(x => x.Id).Skip(skip).Take(request.Take)
                .Include(x => x.Childes)
                .ToListAsync(cancellationToken: cancellationToken);

            return childCategories.Select(x => x.MapChild()).ToList();
        }
    }
}
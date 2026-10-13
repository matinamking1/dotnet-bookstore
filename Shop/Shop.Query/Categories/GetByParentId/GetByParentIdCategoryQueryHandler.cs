using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Categories.DTOs;

namespace Shop.Query.Categories.GetByParentId
{
    public record GetByParentIdCategoryQueryHandler : IQueryHandler<GetByParentIdCategoryQuery, List<ChildCategoryDto>>
    {
        private readonly ShopContext _shopContext;

        public GetByParentIdCategoryQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<List<ChildCategoryDto>> Handle(GetByParentIdCategoryQuery request,
            CancellationToken cancellationToken)
        {
            var childCategories = await _shopContext.Categories
                .Select(x => x.MapChild())
                .Where(x => x.ParentId == request.ParentId)
                .ToListAsync(cancellationToken: cancellationToken);

            return childCategories;
        }
    }
}
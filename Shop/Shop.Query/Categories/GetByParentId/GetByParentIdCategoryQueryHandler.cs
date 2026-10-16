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
                .Where(x => x.ParentId == request.ParentId)
                .Include(x => x.Childes)
                .ToListAsync(cancellationToken: cancellationToken);

            return childCategories.Select(x => x.MapChild()).ToList();
        }
    }
}
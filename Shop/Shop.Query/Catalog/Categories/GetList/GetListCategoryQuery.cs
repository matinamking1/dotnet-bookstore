using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Categories.DTOs;

namespace Shop.Query.Categories.GetList
{
    public record GetListCategoryQuery(int Page = 1, int Take = 100) : IQuery<List<CategoryDto>>;

    public class GetListCategoryQueryHandler : IQueryHandler<GetListCategoryQuery, List<CategoryDto>>
    {
        private readonly ShopContext _shopContext;

        public GetListCategoryQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<List<CategoryDto>> Handle(GetListCategoryQuery request, CancellationToken cancellationToken)
        {
            var skip = Common.Query.Pagination.PageRequest.CalculateOffset(request.Page, request.Take);
            cancellationToken.ThrowIfCancellationRequested();
            var categories = await _shopContext.Categories
                .Where(x => x.ParentId == null)
                .Include(x => x.Childes).ThenInclude(x => x.Childes)
                .OrderByDescending(x => x.Id).Skip(skip).Take(request.Take)
                .ToListAsync(cancellationToken: cancellationToken);

            return categories.Select(x => x.Map() ?? throw new InvalidOperationException("Missing materialized category")).ToList();
        }
    }
}
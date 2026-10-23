using Shop.Query.Catalog.Categories.Shared.DTOs;
using Shop.Query.Catalog.Categories.Shared.Mappers;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Query.Catalog.Categories.Index
{
    public class GetCategoriesQueryHandler : IQueryHandler<GetCategoriesQuery, List<CategoryDto>>
    {
        private readonly ShopContext _shopContext;

        public GetCategoriesQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<List<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            var skip = Common.Query.Pagination.PageRequest.CalculateOffset(request.Page, request.Take);
            cancellationToken.ThrowIfCancellationRequested();
            var categories = await _shopContext.Categories
                .Where(x => x.ParentId == null)
                .Include(x => x.Childes).ThenInclude(x => x.Childes)
                .OrderByDescending(x => x.Id).Skip(skip).Take(request.Take)
                .ToListAsync(cancellationToken: cancellationToken);

            return categories
                .Select(x => x.Map() ?? throw new InvalidOperationException("Missing materialized category")).ToList();
        }
    }
}
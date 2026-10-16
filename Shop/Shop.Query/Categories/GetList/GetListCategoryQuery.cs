using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Categories.DTOs;

namespace Shop.Query.Categories.GetList
{
    public record GetListCategoryQuery : IQuery<List<CategoryDto>>;

    public class GetListCategoryQueryHandler : IQueryHandler<GetListCategoryQuery, List<CategoryDto>>
    {
        private readonly ShopContext _shopContext;

        public GetListCategoryQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<List<CategoryDto>> Handle(GetListCategoryQuery request, CancellationToken cancellationToken)
        {
            var categories = await _shopContext.Categories
                .Where(x => x.ParentId == null)
                .Include(x => x.Childes).ThenInclude(x => x.Childes)
                .OrderByDescending(x => x.Id)
                .ToListAsync(cancellationToken: cancellationToken);

            return categories.Select(x => x.Map()).ToList();
        }
    }
}
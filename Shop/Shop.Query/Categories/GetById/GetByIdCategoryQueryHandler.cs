using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Query.Categories.DTOs;

namespace Shop.Query.Categories.GetById
{
    public class GetByIdCategoryQueryHandler : IQueryHandler<GetByIdCategoryQuery, CategoryDto>
    {
        private readonly ShopContext _shopContext;

        public GetByIdCategoryQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<CategoryDto> Handle(GetByIdCategoryQuery request, CancellationToken cancellationToken)
        {
            var category = await _shopContext.Categories
                .Include(x => x.Childes).ThenInclude(x => x.Childes).FirstOrDefaultAsync(
                x => x.Id == request.CategoryId,
                cancellationToken: cancellationToken);

            return category.Map();
        }
    }
}
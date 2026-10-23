using Shop.Query.Catalog.Categories.Shared.DTOs;
using Shop.Query.Catalog.Categories.Shared.Mappers;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Query.Catalog.Categories.Show
{
    public class GetCategoryByIdQueryHandler : IQueryHandler<GetCategoryByIdQuery, CategoryDto?>
    {
        private readonly ShopContext _shopContext;

        public GetCategoryByIdQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<CategoryDto?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            Shop.Query.Shared.QueryInput.Id(request.CategoryId);
            cancellationToken.ThrowIfCancellationRequested();
            var category = await _shopContext.Categories
                .Include(x => x.Childes).ThenInclude(x => x.Childes).FirstOrDefaultAsync(
                    x => x.Id == request.CategoryId,
                    cancellationToken: cancellationToken);

            return category.Map();
        }
    }
}
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;
using Microsoft.EntityFrameworkCore;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Categories
{
    internal class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ShopContext context) : base(context)
        {
        }

        public override Task<Category?> GetTracking(long id, CancellationToken cancellationToken = default) => Context.Categories.AsTracking()
            .Include(x => x.Childes).ThenInclude(x => x.Childes).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}

using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Infrastructure.Persistent.Ef.Shared;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Authors
{
    internal sealed class AuthorRepository : BaseRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(ShopContext context) : base(context) { }

        public async Task<bool> AllExistAsync(IReadOnlyCollection<long> authorIds, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var ids = authorIds.Distinct().ToArray();
            return ids.Length > 0 && await Context.Authors.CountAsync(x => ids.Contains(x.Id), cancellationToken) == ids.Length;
        }
    }
}

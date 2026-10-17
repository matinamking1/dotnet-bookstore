using Common.Domain.Repository;

namespace Shop.Domain.Catalog.Authors.Repository
{
    public interface IAuthorRepository : IBaseRepository<Author>
    {
        public Task<bool> AllExistAsync(IReadOnlyCollection<long> authorIds, CancellationToken cancellationToken);
    }
}
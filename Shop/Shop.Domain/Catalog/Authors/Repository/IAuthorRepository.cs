using Common.Domain.Repository;

namespace Shop.Domain.Catalog.Authors.Repository
{
    public interface IAuthorRepository : IBaseRepository<Author>
    {
        Task<bool> AllExistAsync(IReadOnlyCollection<long> authorIds, CancellationToken cancellationToken);
    }
}

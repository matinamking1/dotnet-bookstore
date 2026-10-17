using System.Linq.Expressions;

namespace Common.Domain.Repository
{
    public interface IBaseRepository<T> where T : AggregateRoot
    {
        Task<T?> GetAsync(long id, CancellationToken cancellationToken = default);
        Task<T?> GetTracking(long id, CancellationToken cancellationToken = default);
        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        void Add(T entity);
        Task AddRange(ICollection<T> entities, CancellationToken cancellationToken = default);
        void Update(T entity);
        Task<long> Save(CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);
        bool Exists(Expression<Func<T, bool>> expression);
        T? Get(long id);
    }
}

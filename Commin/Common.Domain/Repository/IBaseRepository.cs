using System.Linq.Expressions;

namespace Common.Domain.Repository
{
    public interface IBaseRepository<T> where T : AggregateRoot
    {
        public Task<T?> GetAsync(long id, CancellationToken cancellationToken = default);
        public Task<T?> GetTracking(long id, CancellationToken cancellationToken = default);
        public Task AddAsync(T entity, CancellationToken cancellationToken = default);
        public void Add(T entity);
        public Task AddRange(ICollection<T> entities, CancellationToken cancellationToken = default);
        public void Update(T entity);
        public Task<long> Save(CancellationToken cancellationToken = default);

        public Task<bool> ExistsAsync(Expression<Func<T, bool>> expression,
            CancellationToken cancellationToken = default);

        public bool Exists(Expression<Func<T, bool>> expression);
        public T? Get(long id);
    }
}
using System.Linq.Expressions;

namespace Common.Domain.Repository
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        public Task<T> GetAsync(long id);
        public Task<T?> GetTracking(long id);
        public Task AddAsync(T entity);
        public void Add(T entity);
        public Task AddRange(ICollection<T> entities);
        public void Update(T entity);
        public Task<long> Save();
        public Task<bool> ExistAsync(Expression<Func<T, bool>> expression);
        public bool Exist(Expression<Func<T, bool>> expression);
        public T GetBy(long id);
    }
}
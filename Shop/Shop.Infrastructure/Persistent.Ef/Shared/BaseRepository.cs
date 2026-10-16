using Common.Domain;
using Common.Domain.Repository;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Shop.Infrastructure.Persistent.Ef.Shared
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : AggregateRoot
    {
        protected readonly ShopContext Context;

        public BaseRepository(ShopContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            Context = context;
        }

        public virtual async Task<TEntity?> GetAsync(long id)
        {
            return await Context.Set<TEntity>().FirstOrDefaultAsync(t => t.Id.Equals(id));
        }

        public virtual async Task<TEntity?> GetTracking(long id)
        {
            return await Context.Set<TEntity>().AsTracking().FirstOrDefaultAsync(t => t.Id.Equals(id));
        }

        public async Task AddAsync(TEntity entity)
        {
            await Context.Set<TEntity>().AddAsync(entity);
        }

        void IBaseRepository<TEntity>.Add(TEntity entity)
        {
            Context.Set<TEntity>().Add(entity);
        }

        public async Task AddRange(ICollection<TEntity> entities)
        {
            await Context.Set<TEntity>().AddRangeAsync(entities);
        }

        public void Update(TEntity entity)
        {
            Context.Update(entity);
        }

        public async Task<long> Save()
        {
            return await Context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> expression)
        {
            return await Context.Set<TEntity>().AnyAsync(expression);
        }

        public bool Exists(Expression<Func<TEntity, bool>> expression)
        {
            return Context.Set<TEntity>().Any(expression);
        }

        public TEntity? Get(long id)
        {
            return Context.Set<TEntity>().FirstOrDefault(t => t.Id.Equals(id));
        }
    }
}

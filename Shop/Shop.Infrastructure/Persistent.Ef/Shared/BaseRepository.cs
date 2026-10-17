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

        public virtual async Task<TEntity?> GetAsync(long id, CancellationToken cancellationToken = default)
        {
            return await Context.Set<TEntity>().FirstOrDefaultAsync(t => t.Id.Equals(id), cancellationToken);
        }

        public virtual async Task<TEntity?> GetTracking(long id, CancellationToken cancellationToken = default)
        {
            return await Context.Set<TEntity>().AsTracking().FirstOrDefaultAsync(t => t.Id.Equals(id), cancellationToken);
        }

        public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Context.Set<TEntity>().AddAsync(entity, cancellationToken);
        }

        void IBaseRepository<TEntity>.Add(TEntity entity)
        {
            Context.Set<TEntity>().Add(entity);
        }

        public async Task AddRange(ICollection<TEntity> entities, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Context.Set<TEntity>().AddRangeAsync(entities, cancellationToken);
        }

        public void Update(TEntity entity)
        {
            Context.Update(entity);
        }

        public async Task<long> Save(CancellationToken cancellationToken = default)
        {
            return await Context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> expression, CancellationToken cancellationToken = default)
        {
            return await Context.Set<TEntity>().AnyAsync(expression, cancellationToken);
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

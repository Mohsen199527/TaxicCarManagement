using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Infrastructure
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(object id);
        IQueryable<TEntity> GetAllAsync();
        IQueryable<TEntity> FindAsync(Expression<Func<TEntity, bool>> predicate);
        Task AddAsync(TEntity entity);
        Task<bool> IsExist(Expression<Func<TEntity, bool>> predicate);
        void Update(TEntity entity);
        void Remove(TEntity entity);
    }

    public class GenericRepostitory<TEntity>(AppDbContext ctx)
        : IGenericRepository<TEntity> where TEntity : AggregateRoot
    {
        public async Task AddAsync(TEntity entity)
            => await ctx.Set<TEntity>().AddAsync(entity);

        public IQueryable<TEntity> FindAsync(Expression<Func<TEntity, bool>> predicate)
            => ctx.Set<TEntity>().Where(predicate);

        public IQueryable<TEntity> GetAllAsync()
            => ctx.Set<TEntity>().AsQueryable();

        public async Task<TEntity?> GetByIdAsync(object id)
            => await ctx.Set<TEntity>().FindAsync(id);

        public async Task<bool> IsExist(Expression<Func<TEntity, bool>> predicate)
            => await ctx.Set<TEntity>().AnyAsync(predicate);

        public void Remove(TEntity entity)
            => ctx.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity)
            => ctx.Set<TEntity>().Update(entity);
    }
}

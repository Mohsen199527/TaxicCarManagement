using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.Infrastructure
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : AggregateRoot;
        Task CommitAsync();
    }
    public class UnitOfWork(AppDbContext ctx)
        : IUnitOfWork
    {
        Dictionary<Type, object> repositories = new Dictionary<Type, object>();
        public Task CommitAsync()
        {
            return ctx.SaveChangesAsync();
        }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : AggregateRoot
        {
            if (!repositories.ContainsKey(typeof(TEntity)))
                repositories[typeof(TEntity)] = new GenericRepostitory<TEntity>(ctx);
            return (IGenericRepository<TEntity>)repositories[typeof(TEntity)];
        }
    }
}

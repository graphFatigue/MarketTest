using System.Linq.Expressions;

namespace MarketTest.DAL.Interfaces
{
    public interface IGenericRepository<TEntity>
    {
        IQueryable<TEntity> GetAll(Expression<Func<TEntity, bool>> query);
        IQueryable<TEntity> GetAll();
        Task CreateAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}

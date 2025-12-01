using DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Model;

namespace DBContext.Repository
{
    public class EntityRepository<TEntity> : IEntityRepository<TEntity> where TEntity : Entity
    {
        private readonly DBContext _dbContext;
        private readonly DbSet<TEntity> _dbSet;

        public EntityRepository(DBContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = dbContext.Set<TEntity>();
        }



        public async Task<TEntity> CreateAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public async Task<List<TEntity>> CreateAsync(List<TEntity> entity)
        {
            await _dbSet.AddRangeAsync(entity);
            return entity;
        }


        public async Task Delete(TEntity entity)
        {
            TEntity existing = _dbContext.Set<TEntity>().Find(entity);
            if (existing != null) _dbContext.Set<TEntity>().Remove(existing);
        }

        public async Task Delete(int id)
        {
            TEntity existing = await Find(entity => entity.ID == id);
            if (existing != null)
            {
                _dbContext.Set<TEntity>().Remove(existing);
            }
        }

        public async Task<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbContext.Set<TEntity>().Where(predicate).FirstOrDefaultAsync();
        }

        public async Task<List<TEntity>> Get(System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate)
        {
            return _dbContext.Set<TEntity>().Where(predicate).AsEnumerable<TEntity>().ToList();
        }

        public async Task<List<TEntity>> GetAll()
        {
            return _dbContext.Set<TEntity>().AsEnumerable<TEntity>().ToList();
        }

        public async Task<TEntity> Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);

            return entity;
            //_dbContext.Entry(entity).State = EntityState.Modified;
            // _dbContext.Set<TEntity>().Attach(entity);
        }

    }
}

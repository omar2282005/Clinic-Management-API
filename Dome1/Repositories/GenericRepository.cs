using Dome1.Common;
using Dome1.Data;
using Microsoft.EntityFrameworkCore;

namespace Dome1.Repositories
{
    public class GenericRepository<TEntity>
        : IGenericRepository<TEntity>
        where TEntity : class, IEntity
    {
        protected readonly ClinicDbContext _context;

        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepository(
            ClinicDbContext context)
        {
            _context = context;

            _dbSet = context.Set<TEntity>();
        }

        public List<TEntity> GetAll()
        {
            return _dbSet.ToList();
        }

        public TEntity? GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public void Add(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        public void Update(TEntity entity)
        {
            _dbSet.Update(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public void Save()
        {
            throw new NotImplementedException();
        }
    }
}
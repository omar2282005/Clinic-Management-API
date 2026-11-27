using Dome1.Common;
namespace Dome1.Repositories
    {
        public interface IGenericRepository<TEntity>
            where TEntity : class,IEntity
        {
            List<TEntity> GetAll();

            TEntity? GetById(int id);

            void Add(TEntity entity);

            void Update(TEntity entity);

            void Delete(TEntity entity);

            void Save();
        }
    }


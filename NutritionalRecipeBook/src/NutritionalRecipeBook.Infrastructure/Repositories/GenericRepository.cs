using Microsoft.EntityFrameworkCore;
using NutritionalRecipeBook.Domain.Interfaces;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Services;

namespace NutritionalRecipeBook.Infrastructure.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class, IBaseEntity
    {
        protected readonly DbSet<TEntity> _entities;

        public GenericRepository(ApplicationContext applicationContext)
        {
            _entities = applicationContext.Set<TEntity>();
        }

        public virtual TEntity Add(TEntity entity)
        {
            return _entities.Add(entity).Entity;
        }

        public TEntity Delete(TEntity entity)
        {
            return _entities.Remove(entity).Entity;
        }

        public virtual IEnumerable<TEntity> GetAll()
        {
            return _entities;
        }

        public virtual TEntity GetById(int id)
        {
            return _entities.Find(id);
        }

        public TEntity Update(TEntity entity)
        {
            return _entities.Update(entity).Entity;
        }
    }
}
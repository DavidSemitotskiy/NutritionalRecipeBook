using NutritionalRecipeBook.Domain.Interfaces;

namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : class, IBaseEntity
    {
        public IEnumerable<TEntity> GetAll();

        public TEntity GetById(int id);

        public TEntity Add(TEntity entity);

        public TEntity Delete(TEntity entity);

        public TEntity Update(TEntity entity);
    }
}
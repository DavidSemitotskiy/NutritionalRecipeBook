using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface IRatingRepository : IGenericRepository<Rating>
    {
        public Rating Find(int userId, int recipeId);
    }
}
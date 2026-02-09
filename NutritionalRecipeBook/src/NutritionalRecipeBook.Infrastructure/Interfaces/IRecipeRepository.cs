using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface IRecipeRepository : IGenericRepository<Recipe>
    {
        public IEnumerable<Recipe> SearchRecipes(SearchRecipesFilter searchRecipesFilter);

        public IEnumerable<Recipe> GetByIds(IEnumerable<int> ids);

        public IEnumerable<Recipe> Add(IEnumerable<Recipe> recipes);
    }
}
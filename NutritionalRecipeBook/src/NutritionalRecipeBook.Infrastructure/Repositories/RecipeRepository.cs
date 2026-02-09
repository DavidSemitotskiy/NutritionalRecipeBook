using Microsoft.EntityFrameworkCore;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Services;

namespace NutritionalRecipeBook.Infrastructure.Repositories
{
    public class RecipeRepository : GenericRepository<Recipe>, IRecipeRepository
    {
        public RecipeRepository(ApplicationContext applicationContext) : base(applicationContext)
        {
        }

        public override IEnumerable<Recipe> GetAll()
        {
            var recipes = _entities.Include(recipe => recipe.Ratings);
            
            return recipes;
        }

        public override Recipe GetById(int id)
        {
            var recipe = _entities
                .Include(recipe => recipe.CookingSteps)
                .Include(recipe => recipe.RecipeIngredients)
                .Include(recipe => recipe.Ratings)
                .Include(recipe => recipe.Comments)
                .FirstOrDefault(recipe => recipe.Id == id);

            return recipe;
        }

        public IEnumerable<Recipe> SearchRecipes(SearchRecipesFilter searchRecipesFilter)
        {
            IQueryable<Recipe> searchedRecipes = _entities.Include(recipe => recipe.Ratings);

            if (searchRecipesFilter.IgnoreId != null)
            {
                searchedRecipes = searchedRecipes.Where(recipe => recipe.Id != searchRecipesFilter.IgnoreId);
            }

            if (searchRecipesFilter.Count != null)
            {
                searchedRecipes = searchedRecipes
                    .OrderBy(recipe => recipe.Id)
                    .Take((int)searchRecipesFilter.Count);
            }

            return searchedRecipes;
        }

        public IEnumerable<Recipe> GetByIds(IEnumerable<int> ids)
        {
            var recipes = _entities
                .Include(recipe => recipe.CookingSteps)
                .Include(recipe => recipe.RecipeIngredients)
                .Where(recipe => ids.Contains(recipe.Id));

            return recipes;
        }

        public IEnumerable<Recipe> Add(IEnumerable<Recipe> recipes)
        {
            foreach (var recipe in recipes)
            {
                Add(recipe);
            }

            return recipes;
        }
    }
}
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IRecipeService
    {
        public IEnumerable<Recipe> GetAll();

        public Recipe GetById(int id);

        public IEnumerable<Recipe> SearchRecipes(SearchRecipesFilter searchRecipesFilter);

        public Task<Recipe> AddAsync(int userId, RecipeDTO recipeDTO);

        public Task<int> DeleteAsync(int userId, int id);

        public Task<Recipe> UpdateAsync(int userId, int id, RecipeDTO recipeDTO);
    }
}
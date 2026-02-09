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

        public Task<Recipe> AddAsync(string userId, RecipeDTO recipeDTO);

        public Task<int> DeleteAsync(string userId, int id);

        public Task<Recipe> UpdateAsync(string userId, int id, RecipeDTO recipeDTO);
    }
}
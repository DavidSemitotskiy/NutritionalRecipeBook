using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.DTOs;

namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface INutritionixApiService
    {
        public Task<NutrientsResult> GetNutrientsAsync(IEnumerable<RecipeIngredient> ingredients);
    }
}
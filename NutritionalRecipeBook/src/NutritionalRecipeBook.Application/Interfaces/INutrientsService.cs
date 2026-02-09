using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface INutrientsService
    {
        public Task AddNutrientsToIngredientsAsync(IEnumerable<RecipeIngredient> ingredients);
    }
}
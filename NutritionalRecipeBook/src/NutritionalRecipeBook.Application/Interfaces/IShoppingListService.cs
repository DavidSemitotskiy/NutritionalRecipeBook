using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IShoppingListService
    {
        public ShoppingList GetByUserId(string userId);

        public Task<ShoppingList> AddIngredientsAsync(string userId, IEnumerable<ShoppingListIngredientDTO> ingredients);
    }
}
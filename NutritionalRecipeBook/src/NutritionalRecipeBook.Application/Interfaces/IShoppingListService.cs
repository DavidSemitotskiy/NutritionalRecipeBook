using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IShoppingListService
    {
        public ShoppingList GetByUserId(int userId);

        public Task<ShoppingList> AddIngredientsAsync(int userId, IEnumerable<ShoppingListIngredientDTO> ingredients);
    }
}
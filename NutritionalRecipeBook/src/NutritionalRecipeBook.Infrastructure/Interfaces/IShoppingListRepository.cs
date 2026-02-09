using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface IShoppingListRepository : IGenericRepository<ShoppingList>
    {
        public ShoppingList GetByUserId(string userId);
    }
}
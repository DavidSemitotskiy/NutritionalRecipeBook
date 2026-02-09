using Microsoft.EntityFrameworkCore;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Services;

namespace NutritionalRecipeBook.Infrastructure.Repositories
{
    public class ShoppingListRepository : GenericRepository<ShoppingList>, IShoppingListRepository
    {
        public ShoppingListRepository(ApplicationContext applicationContext) : base(applicationContext)
        {
        }

        public ShoppingList GetByUserId(int userId)
        {
            var shoppingList = _entities
                .Include(shoppingList => shoppingList.ShoppingListIngredients)
                .FirstOrDefault(shoppingList => shoppingList.UserId == userId);

            return shoppingList;
        }
    }
}
using Dapper;
using Z.Dapper.Plus;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Resources.Scripts.ShoppingList;

namespace NutritionalRecipeBook.Infrastructure.Repositories
{
    public class DapperShoppingListRepository : IShoppingListRepository
    {
        private readonly IConnectionFactory _connectionFactory;

        public DapperShoppingListRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public ShoppingList Add(ShoppingList shoppingList)
        {
            using var connection = _connectionFactory.Create();

            connection
                .BulkInsert(shoppingList)
                .ThenBulkInsert(shoppingList => shoppingList.ShoppingListIngredients);

            return shoppingList;
        }

        public ShoppingList Delete(ShoppingList shoppingList)
        {
            using var connection = _connectionFactory.Create();
            connection.SingleDelete(shoppingList);

            return shoppingList;
        }

        public IEnumerable<ShoppingList> GetAll()
        {
            using var connection = _connectionFactory.Create();

            return connection.Query<ShoppingList>(ShoppingListScripts.GetAll);
        }

        public ShoppingList GetById(int id)
        {
            using var connection = _connectionFactory.Create();

            return connection.QueryFirstOrDefault<ShoppingList>(ShoppingListScripts.GetById, new
            {
                Id = id
            });
        }

        public ShoppingList GetByUserId(string userId)
        {
            using var connection = _connectionFactory.Create();
            var shoppingListDictionary = new Dictionary<int, ShoppingList>();

            connection.Query<ShoppingList, ShoppingListIngredient, ShoppingList>(
                ShoppingListScripts.GetByUserId,
                (shoppingList, shoppingListIngredient) =>
                {
                    if (!shoppingListDictionary.TryGetValue(shoppingList.Id, out var existingShoppingList))
                    {
                        existingShoppingList = shoppingList;
                        existingShoppingList.ShoppingListIngredients = new List<ShoppingListIngredient>();
                        shoppingListDictionary.Add(shoppingList.Id, shoppingList);
                    }

                    existingShoppingList.ShoppingListIngredients.Add(shoppingListIngredient);

                    return existingShoppingList;
                },
                new
                {
                    UserId = userId
                });

            return shoppingListDictionary.Values.FirstOrDefault();
        }

        public ShoppingList Update(ShoppingList shoppingList)
        {
            using var connection = _connectionFactory.Create();

            connection
                .BulkUpdate(shoppingList)
                .ThenBulkMerge(shoppingList => shoppingList.ShoppingListIngredients);

            return shoppingList;
        }
    }
}
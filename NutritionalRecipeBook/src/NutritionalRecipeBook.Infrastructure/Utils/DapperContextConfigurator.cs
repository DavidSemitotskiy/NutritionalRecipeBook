using Z.Dapper.Plus;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Infrastructure.Utils
{
    public static class DapperContextConfigurator
    {
        public static void Configure()
        {
            DapperPlusManager
                .Entity<Recipe>()
                .Table(TableNames.RecipeTable)
                .Key(recipe => recipe.Id)
                .Identity(recipe => recipe.Id, true)
                .AfterAction((actionKind, recipe) => {
                    if (actionKind != DapperPlusActionKind.Insert && actionKind != DapperPlusActionKind.Update)
                    {
                        return;
                    }

                    PropagateForeignKey(
                        recipe.CookingSteps,
                        cookingStep => cookingStep.RecipeId = recipe.Id);

                    PropagateForeignKey(
                        recipe.RecipeIngredients,
                        recipeIngredient => recipeIngredient.RecipeId = recipe.Id);
                });

            DapperPlusManager
                .Entity<CookingStep>()
                .Table(TableNames.CookingStepTable)
                .Key(cookingStep => cookingStep.Id)
                .Identity(cookingStep => cookingStep.Id, true);

            DapperPlusManager
                .Entity<RecipeIngredient>()
                .Table(TableNames.RecipeIngredientTable)
                .Key (recipeIngredient => recipeIngredient.Id)
                .Identity(recipeIngredient => recipeIngredient.Id, true);

            DapperPlusManager
                .Entity<ShoppingList>()
                .Table(TableNames.ShoppingListTable)
                .Key(shoppingList => shoppingList.Id)
                .Identity(shoppingList => shoppingList.Id, true)
                .AfterAction((actionKind, shoppingList) => {
                    if (actionKind != DapperPlusActionKind.Insert && actionKind != DapperPlusActionKind.Update)
                    {
                        return;
                    }

                    PropagateForeignKey(
                        shoppingList.ShoppingListIngredients,
                        shoppingListIngredient => shoppingListIngredient.ShoppingListId = shoppingList.Id);
                });

            DapperPlusManager
                .Entity<ShoppingListIngredient>()
                .Table(TableNames.ShoppingListIngredientTable)
                .Key(shoppingListIngredient => shoppingListIngredient.Id)
                .Identity(shoppingList => shoppingList.Id, true);
        }

        private static void PropagateForeignKey<TEntity>(ICollection<TEntity> entitiesToPropagate, Action<TEntity> propagateAction) where TEntity : BaseEntity
        {
            if (entitiesToPropagate == null)
            {
                return;
            }

            foreach (var entityToPropagate in entitiesToPropagate)
            {
                propagateAction.Invoke(entityToPropagate);
            }
        }
    }
}
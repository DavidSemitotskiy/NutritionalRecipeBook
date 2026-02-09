using Dapper;
using Z.Dapper.Plus;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Resources.Scripts.Recipe;

namespace NutritionalRecipeBook.Infrastructure.Repositories
{
    public class DapperRecipeRepository : IRecipeRepository
    {
        private const string IgnoreIdFilter = " WHERE r.Id != @IgnoreId";

        private readonly IConnectionFactory _connectionFactory;

        public DapperRecipeRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Recipe> GetAll()
        {
            return GetRecipesWithRatings(RecipeScripts.GetAll);
        }

        public Recipe GetById(int id)
        {
            using var connection = _connectionFactory.Create();
            var recipeDictionary = new Dictionary<int, Recipe>();

            connection.Query<Recipe, CookingStep, RecipeIngredient, Rating, Comment, Recipe>(
                RecipeScripts.GetById,
                (recipe, cookingStep, recipeIngredient, rating, comment) =>
                {
                    if (!recipeDictionary.TryGetValue(recipe.Id, out var existingRecipe))
                    {
                        existingRecipe = recipe;
                        existingRecipe.CookingSteps = new List<CookingStep>();
                        existingRecipe.RecipeIngredients = new List<RecipeIngredient>();
                        existingRecipe.Ratings = new List<Rating>();
                        existingRecipe.Comments = new List<Comment>();
                        recipeDictionary.Add(recipe.Id, recipe);
                    }

                    AddRelatedEntityIfNotNull(cookingStep, existingRecipe.CookingSteps);
                    AddRelatedEntityIfNotNull(recipeIngredient, existingRecipe.RecipeIngredients);
                    AddRelatedEntityIfNotNull(rating, existingRecipe.Ratings);
                    AddRelatedEntityIfNotNull(comment, existingRecipe.Comments);

                    return recipe;
                },
                new
                {
                    Id = id
                });

            return recipeDictionary.Values.FirstOrDefault();
        }

        public IEnumerable<Recipe> SearchRecipes(SearchRecipesFilter searchRecipesFilter)
        {
            var ignoreIdFilter = searchRecipesFilter.IgnoreId == null ? null : IgnoreIdFilter;
            var sql = string.Format(RecipeScripts.Search, ignoreIdFilter);

            return GetRecipesWithRatings(sql, new
            {
                searchRecipesFilter.IgnoreId,
                StartRow = 1,
                EndRow = searchRecipesFilter.Count ?? int.MaxValue
            });
        }

        public IEnumerable<Recipe> GetByIds(IEnumerable<int> ids)
        {
            using var connection = _connectionFactory.Create();
            var recipeDictionary = new Dictionary<int, Recipe>();

            connection.Query<Recipe, CookingStep, RecipeIngredient, Recipe>(
                RecipeScripts.GetByIds,
                (recipe, cookingStep, recipeIngredient) =>
                {
                    if (!recipeDictionary.TryGetValue(recipe.Id, out var existingRecipe))
                    {
                        existingRecipe = recipe;
                        existingRecipe.CookingSteps = new List<CookingStep>();
                        existingRecipe.RecipeIngredients = new List<RecipeIngredient>();
                        recipeDictionary.Add(recipe.Id, recipe);
                    }

                    AddRelatedEntityIfNotNull(cookingStep, existingRecipe.CookingSteps);
                    AddRelatedEntityIfNotNull(recipeIngredient, existingRecipe.RecipeIngredients);

                    return recipe;
                },
                new
                {
                    Ids = ids.ToArray()
                });

            return recipeDictionary.Values;
        }

        public IEnumerable<Recipe> Add(IEnumerable<Recipe> recipes)
        {
            using var connection = _connectionFactory.Create();

            connection
                .BulkInsert(recipes)
                .AlsoBulkInsert(recipe => recipe.RecipeIngredients)
                .AlsoBulkInsert(recipe => recipe.CookingSteps);

            return recipes;
        }

        public Recipe Add(Recipe recipe)
        {
            return Add([recipe]).First();
        }

        public Recipe Delete(Recipe recipe)
        {
            using var connection = _connectionFactory.Create();
            connection.SingleDelete(recipe);

            return recipe;
        }

        public Recipe Update(Recipe recipe)
        {
            using var connection = _connectionFactory.Create();
            var existingCookingSteps = GetRelatedEntities<CookingStep>(RecipeScripts.GetCookingSteps, recipe.Id);
            var existingRecipeIngredients = GetRelatedEntities<RecipeIngredient>(RecipeScripts.GetRecipeIngredients, recipe.Id);

            connection
                .BulkUpdate(recipe)
                .AlsoBulkDelete(recipe => existingCookingSteps)
                .AlsoBulkDelete(recipe => existingRecipeIngredients)
                .AlsoBulkInsert(recipe => recipe.CookingSteps)
                .AlsoBulkInsert(recipe => recipe.RecipeIngredients);

            return recipe;
        }

        private IEnumerable<Recipe> GetRecipesWithRatings(string sql, object parameters = null)
        {
            using var connection = _connectionFactory.Create();
            var recipeDictionary = new Dictionary<int, Recipe>();

            connection.Query<Recipe, Rating, Recipe>(
                sql,
                (recipe, rating) =>
                {
                    if (!recipeDictionary.TryGetValue(recipe.Id, out var existingRecipe))
                    {
                        existingRecipe = recipe;
                        existingRecipe.Ratings = new List<Rating>();
                        recipeDictionary.Add(recipe.Id, existingRecipe);
                    }

                    AddRelatedEntityIfNotNull(rating, existingRecipe.Ratings);

                    return existingRecipe;
                },
                param: parameters
            );

            return recipeDictionary.Values;
        }

        private void AddRelatedEntityIfNotNull<TEntity>(TEntity entity, ICollection<TEntity> relatedEntities) where TEntity : BaseEntity
        {
            if (entity == null || relatedEntities.Any(relatedEntity => relatedEntity.Id == entity.Id))
            {
                return;
            }

            relatedEntities.Add(entity);
        }

        private IEnumerable<TEntity> GetRelatedEntities<TEntity>(string sql, int recipeId) where TEntity : BaseEntity
        {
            using var connection = _connectionFactory.Create();

            return connection.Query<TEntity>(sql, new
            {
                RecipeId = recipeId
            });
        }
    }
}
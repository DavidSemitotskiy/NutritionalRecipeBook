using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using NutritionalRecipeBook.Application.ContractResolvers;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Wrappers
{
    public class RecipeConverterWrapper : IRecipeConverter
    {
        public string Serialize(IEnumerable<Recipe> recipes)
        {
            recipes = recipes.Select(recipe =>
            {
                recipe.RecipeIngredients = recipe.RecipeIngredients.Any() ? recipe.RecipeIngredients : null;
                recipe.CookingSteps = recipe.CookingSteps.Any() ? recipe.CookingSteps : null;

                return recipe;
            });

            var serializedRecipes = JsonConvert.SerializeObject(recipes, new JsonSerializerSettings
            {
                ContractResolver = new RecipeContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            });

            return serializedRecipes;
        }

        public async Task<IEnumerable<RecipeDTO>> DeserializeAsync(Stream stream)
        {
            using var readStream = new StreamReader(stream);
            var serializedRecipeDTOs = await readStream.ReadToEndAsync();

            var jArray = JArray.Parse(serializedRecipeDTOs, new JsonLoadSettings
            {
                DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
            });

            var deserializedRecipeDTOs = jArray.ToObject<IEnumerable<RecipeDTO>>();

            return deserializedRecipeDTOs;
        }
    }
}
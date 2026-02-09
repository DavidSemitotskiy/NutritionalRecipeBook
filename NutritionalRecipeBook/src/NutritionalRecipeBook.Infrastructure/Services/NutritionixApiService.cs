using System.Text;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.DTOs;
using NutritionalRecipeBook.Infrastructure.Exceptions;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Infrastructure.Services
{
    public class NutritionixApiService : INutritionixApiService
    {
        private const string NutrientsEndpoint = "/v2/natural/nutrients";

        private readonly INutritionixHttpClient _nutritionixHttpClient;
        private readonly INutritionixConverter _nutritionixConverter;

        public NutritionixApiService(
            INutritionixHttpClient nutritionixHttpClient,
            INutritionixConverter nutritionixConverter)
        {
            _nutritionixHttpClient = nutritionixHttpClient;
            _nutritionixConverter = nutritionixConverter;
        }

        public async Task<NutrientsResult> GetNutrientsAsync(IEnumerable<RecipeIngredient> ingredients)
        {
            var query = CreateQuery(ingredients);
            var httpResponse = await _nutritionixHttpClient.PostAsJsonAsync(NutrientsEndpoint, new { query });
            return await ResolveResponseAsync<NutrientsResult>(httpResponse);
        }

        private string CreateQuery(IEnumerable<RecipeIngredient> ingredients)
        {
            StringBuilder stringBuilder = new StringBuilder();

            foreach (var ingredient in ingredients)
            {
                stringBuilder.AppendLine($"{ingredient.Quantity} {Enum.GetName(ingredient.Measurement)} {ingredient.IngredientName}");
            }

            return stringBuilder.ToString();
        }

        private async Task<TResult> ResolveResponseAsync<TResult>(HttpResponseMessage httpResponse) where TResult : class
        {
            var stringContent = await httpResponse.Content.ReadAsStringAsync();

            if (!httpResponse.IsSuccessStatusCode)
            {
                var nutritionixError = _nutritionixConverter.Deserialize<NutritionixError>(stringContent);
                throw new NutritionixException(nutritionixError);
            }

            return _nutritionixConverter.Deserialize<TResult>(stringContent);
        }
    }
}
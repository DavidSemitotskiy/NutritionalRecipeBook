using AutoMapper;
using Microsoft.Extensions.Logging;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.DTOs;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Services
{
    public class NutrientsService : INutrientsService
    {
        private const string NutritionixErrorLogMessage = "Failed to retrieve nutrients for ingredients: {@RecipeIngredients}.";

        private readonly INutritionixApiService _nutritionixApiService;
        private readonly ILogger<NutrientsService> _logger;
        private readonly IMapper _mapper;

        public NutrientsService(
            INutritionixApiService nutritionixApiService,
            ILogger<NutrientsService> logger,
            IMapper mapper)
        {
            _nutritionixApiService = nutritionixApiService;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task AddNutrientsToIngredientsAsync(IEnumerable<RecipeIngredient> ingredients)
        {
            try
            {
                var nutrientsResult = await _nutritionixApiService.GetNutrientsAsync(ingredients);
                AddNutrients(ingredients, nutrientsResult);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, NutritionixErrorLogMessage, ingredients);
            }
        }

        private void AddNutrients(IEnumerable<RecipeIngredient> ingredients, NutrientsResult nutrientsResult)
        {
            var listIngredients = ingredients.ToList();

            foreach (var foodNutrients in nutrientsResult.Foods)
            {
                var ingredientToAddNutrients = listIngredients.FirstOrDefault(ingredient =>
                    ingredient.IngredientName.ToLower() == foodNutrients.FoodName.ToLower() &&
                    ingredient.Measurement.ToString().ToLower() == foodNutrients.ServingUnit.ToLower() &&
                    ingredient.Quantity == foodNutrients.ServingQuantity);

                _mapper.Map(foodNutrients, ingredientToAddNutrients);
                listIngredients.Remove(ingredientToAddNutrients);
            }
        }
    }
}
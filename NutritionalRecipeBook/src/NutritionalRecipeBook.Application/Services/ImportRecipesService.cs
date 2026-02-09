using AutoMapper;
using FluentValidation;
using Newtonsoft.Json;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Services
{
    public class ImportRecipesService : IImportRecipesService
    {
        private const string InvalidJsonFormatMessage = "Recipes import failed due to invalid JSON format.";

        private readonly IRecipeRepository _recipeRepository;
        private readonly IRecipeConverter _recipeConverter;
        private readonly IUnitOfWorkService _unitOfWorkService;
        private readonly INutrientsService _nutrientsService;
        private readonly IValidator<IEnumerable<RecipeDTO>> _recipeDTOsValidator;
        private readonly IMapper _mapper;

        public ImportRecipesService(
            IRecipeRepository recipeRepository,
            IRecipeConverter recipeConverter,
            IUnitOfWorkService unitOfWorkService,
            INutrientsService nutrientsService,
            IValidator<IEnumerable<RecipeDTO>> recipeDTOsValidator,
            IMapper mapper)
        {
            _recipeRepository = recipeRepository;
            _recipeConverter = recipeConverter;
            _unitOfWorkService = unitOfWorkService;
            _nutrientsService = nutrientsService;
            _recipeDTOsValidator = recipeDTOsValidator;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Recipe>> ImportAsync(string userId, Stream stream)
        {
            var deserializedRecipeDTOs = await DeserializeRecipeDTOsAsync(stream);
            var validationResult = _recipeDTOsValidator.Validate(deserializedRecipeDTOs);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var recipes = _mapper.Map<IEnumerable<Recipe>>(deserializedRecipeDTOs);
            recipes = recipes.Select(recipe =>
            {
                recipe.UserId = userId;
                return recipe;
            });

            var ingredients = recipes.SelectMany(recipe => recipe.RecipeIngredients);
            await _nutrientsService.AddNutrientsToIngredientsAsync(ingredients);

            var addedRecipes = _recipeRepository.Add(recipes);
            await _unitOfWorkService.SaveChangesAsync();

            return addedRecipes;
        }

        private async Task<IEnumerable<RecipeDTO>> DeserializeRecipeDTOsAsync(Stream stream)
        {
            try
            {
                var deserializedRecipeDTOs = await _recipeConverter.DeserializeAsync(stream);

                return deserializedRecipeDTOs;
            }
            catch (JsonException)
            {
                throw new ValidationException(InvalidJsonFormatMessage);
            }
        }
    }
}
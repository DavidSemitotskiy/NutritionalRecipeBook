using AutoMapper;
using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Exceptions;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Services
{
    public class RecipeService : IRecipeService
    {
        private const string UserNotAllowedToDeleteRecipeMessage = "User not allowed to delete the recipe.";
        private const string UserNotAllowedToUpdateRecipeMessage = "User not allowed to update the recipe.";

        private readonly IRecipeRepository _recipeRepository;
        private readonly IUnitOfWorkService _unitOfWorkService;
        private readonly IMapper _mapper;
        private readonly IValidator<RecipeDTO> _recipeDTOValidator;
        private readonly INutrientsService _nutrientsService;
        private readonly IMultimediaService _multimediaService;

        public RecipeService(
            IRecipeRepository recipeRepository,
            IUnitOfWorkService unitOfWorkService,
            IMapper mapper,
            IValidator<RecipeDTO> recipeDTOValidator,
            INutrientsService nutrientsService,
            IMultimediaService multimediaService)
        {
            _recipeRepository = recipeRepository;
            _unitOfWorkService = unitOfWorkService;
            _mapper = mapper;
            _recipeDTOValidator = recipeDTOValidator;
            _nutrientsService = nutrientsService;
            _multimediaService = multimediaService;
        }

        public IEnumerable<Recipe> GetAll()
        {
            var recipes = _recipeRepository.GetAll();
            _multimediaService.AddPhotoLink(recipes);

            return recipes;
        }

        public Recipe GetById(int id)
        {
            var recipe = _recipeRepository.GetById(id);

            if (recipe != null)
            {
                _multimediaService.AddPhotoLink([recipe]);
            }

            return recipe;
        }

        public IEnumerable<Recipe> SearchRecipes(SearchRecipesFilter searchRecipesFilter)
        {
            var recipes = _recipeRepository.SearchRecipes(searchRecipesFilter);
            _multimediaService.AddPhotoLink(recipes);

            return recipes;
        }

        public async Task<Recipe> AddAsync(string userId, RecipeDTO recipeDTO)
        {
            ValidateRecipeDTO(recipeDTO);

            var recipeToCreate = _mapper.Map<Recipe>(recipeDTO);
            recipeToCreate.UserId = userId;
            recipeToCreate.PhotoFileName = await _multimediaService.UpdateRecipePhotoAsync(null, recipeDTO.Photo);
            
            // TODO: Use multimedia file for generating unique video tutorial file name.
            recipeToCreate.VideoTutorialFileName = recipeDTO.VideoTutorialName;

            await _nutrientsService.AddNutrientsToIngredientsAsync(recipeToCreate.RecipeIngredients);

            var createdRecipe = _recipeRepository.Add(recipeToCreate);
            await _unitOfWorkService.SaveChangesAsync();

            _multimediaService.AddPhotoLink([createdRecipe]);

            return createdRecipe;
        }

        public async Task<int> DeleteAsync(string userId, int id)
        {
            var recipeToDelete = _recipeRepository.GetById(id);

            if (recipeToDelete == null)
            {
                return -1;
            }

            ValidatePermission(userId, recipeToDelete, UserNotAllowedToDeleteRecipeMessage);

            var deletedRecipe = _recipeRepository.Delete(recipeToDelete);
            await _multimediaService.UpdateRecipePhotoAsync(deletedRecipe.PhotoFileName, null);
            await _unitOfWorkService.SaveChangesAsync();

            return deletedRecipe.Id;
        }

        public async Task<Recipe> UpdateAsync(string userId, int id, RecipeDTO recipeDTO)
        {
            ValidateRecipeDTO(recipeDTO);

            var recipeToUpdate = _recipeRepository.GetById(id);

            if (recipeToUpdate == null)
            {
                return recipeToUpdate;
            }

            ValidatePermission(userId, recipeToUpdate, UserNotAllowedToUpdateRecipeMessage);

            recipeToUpdate = _mapper.Map(recipeDTO, recipeToUpdate);
            recipeToUpdate.PhotoFileName = await _multimediaService.UpdateRecipePhotoAsync(
                recipeToUpdate.PhotoFileName,
                recipeDTO.Photo);

            await _nutrientsService.AddNutrientsToIngredientsAsync(recipeToUpdate.RecipeIngredients);

            var updatedRecipe = _recipeRepository.Update(recipeToUpdate);
            await _unitOfWorkService.SaveChangesAsync();

            _multimediaService.AddPhotoLink([updatedRecipe]);

            return updatedRecipe;
        }

        private void ValidateRecipeDTO(RecipeDTO recipeDTO)
        {
            var validationResult = _recipeDTOValidator.Validate(recipeDTO);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
        }

        private void ValidatePermission(string userId, Recipe recipe, string notAllowedMessage)
        {
            if (recipe.UserId.ToLower() != userId.ToLower())
            {
                throw new ForbiddenException(notAllowedMessage);
            }
        }
    }
}
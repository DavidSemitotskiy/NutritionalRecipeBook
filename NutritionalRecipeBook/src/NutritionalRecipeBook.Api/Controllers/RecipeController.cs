using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using NutritionalRecipeBook.Api.Extensions;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Exceptions;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class RecipeController : ControllerBase
    {
        private const string DeleteRecipeNotFoundLogMessage = "Recipe with Id: {RecipeId} not found to delete.";
        private const string UpdateRecipeNotFoundLogMessage = "Recipe with Id: {RecipeId} not found to update.";
        private const string FailedRecipeUpdateLogMessage = "Validation failed for update recipe request with errors: {@ValidationErrors}.";
        private const string UserNotAllowedToUpdateRecipeLogMessage = "User not allowed to update the recipe. RecipeId: {RecipeId}, AttemptingUserId: {AttemptingUserId}.";
        private const string UserNotAllowedToDeleteRecipeLogMessage = "User not allowed to delete the recipe. RecipeId: {RecipeId}, AttemptingUserId: {AttemptingUserId}.";
        private const string FailedRecipeCreationLogMessage = "Validation failed for create recipe request with errors: {@ValidationErrors}.";

        private readonly IRecipeService _recipeService;
        private readonly ILogger<RecipeController> _logger;

        public RecipeController(
            IRecipeService recipeService,
            ILogger<RecipeController> logger)
        {
            _recipeService = recipeService;
            _logger = logger;
        }

        [HttpGet]
        [Route("recipes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetRecipes()
        {
            var recipes = _recipeService.GetAll();

            return Ok(recipes);
        }

        [HttpGet]
        [Route("recipes/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetRecipeById([FromRoute] int id)
        {
            var recipe = _recipeService.GetById(id);

            return Ok(recipe);
        }

        [HttpPost]
        [Route("recipes/search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult SearchRecipes([FromBody] SearchRecipesFilter searchFilter)
        {
            var recipes = _recipeService.SearchRecipes(searchFilter);

            return Ok(recipes);
        }

        [Authorize]
        [HttpPost]
        [Route("recipes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> CreateRecipe([FromBody] RecipeDTO recipeDTO)
        {
            try
            {
                var userId = User.GetId();
                var createdRecipe = await _recipeService.AddAsync(userId, recipeDTO);

                return Ok(createdRecipe);
            }
            catch (ValidationException exception)
            {
                _logger.LogError(FailedRecipeCreationLogMessage, exception.Errors);
                throw;
            }
        }

        [Authorize]
        [HttpDelete]
        [Route("recipes/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteRecipe([FromRoute] int id)
        {
            var userId = User.GetId();

            try
            {
                var deletedRecipeId = await _recipeService.DeleteAsync(userId, id);

                if (deletedRecipeId == -1)
                {
                    _logger.LogError(DeleteRecipeNotFoundLogMessage, id);
                }

                return Ok(deletedRecipeId);
            }
            catch (ForbiddenException)
            {
                _logger.LogError(UserNotAllowedToDeleteRecipeLogMessage, id, userId);
                throw;
            }
        }

        [Authorize]
        [HttpPut]
        [Route("recipes/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateRecipe([FromRoute] int id, [FromBody] RecipeDTO recipeDTO)
        {
            var userId = User.GetId();

            try
            {
                var updatedRecipe = await _recipeService.UpdateAsync(userId, id, recipeDTO);

                if (updatedRecipe == null)
                {
                    _logger.LogError(UpdateRecipeNotFoundLogMessage, id);
                }

                return Ok(updatedRecipe);
            }
            catch (ValidationException exception)
            {
                _logger.LogError(FailedRecipeUpdateLogMessage, exception.Errors);
                throw;
            }
            catch (ForbiddenException)
            {
                _logger.LogError(UserNotAllowedToUpdateRecipeLogMessage, id, userId);
                throw;
            }
        }
    }
}
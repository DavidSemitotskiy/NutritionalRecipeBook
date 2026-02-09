using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using NutritionalRecipeBook.Api.Extensions;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Interfaces;

namespace NutritionalRecipeBook.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class RatingController : ControllerBase
    {
        private const string FailedRatingCreationLogMessage = "Validation failed for create rating request with errors: {@ValidationErrors}.";
        private const string FailedRatingUpdateLogMessage = "Validation failed for update rating request with errors: {@ValidationErrors}.";
        private const string RecipeNotFoundToAddRatingLogMessage = "Recipe with Id: {RecipeId} not found to add the rating.";
        private const string UpdateRatingNotFoundLogMessage = "The rating for user Id: {UserId} and recipe Id: {RecipeId} does not exist for updating.";

        private readonly IRatingService _ratingService;
        private readonly ILogger<RatingController> _logger;

        public RatingController(
            IRatingService ratingService,
            ILogger<RatingController> logger)
        {
            _ratingService = ratingService;
            _logger = logger;
        }

        [HttpPost]
        [Route("{recipeId:int}/ratings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddRating([FromRoute] int recipeId, [FromBody] RatingDTO ratingDTO)
        {
            try
            {
                var userId = User.GetId();
                var createdRating = await _ratingService.AddAsync(userId, recipeId, ratingDTO);

                if (createdRating == null)
                {
                    _logger.LogError(RecipeNotFoundToAddRatingLogMessage, recipeId);
                }

                return Ok(createdRating);
            }
            catch (ValidationException exception) when (!exception.Errors.Any())
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            catch (ValidationException exception)
            {
                _logger.LogError(FailedRatingCreationLogMessage, exception.Errors);
                throw;
            }
        }

        [HttpPut]
        [Route("{recipeId:int}/ratings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateRating([FromRoute] int recipeId, [FromBody] RatingDTO ratingDTO)
        {
            try
            {
                var userId = User.GetId();
                var updatedRating = await _ratingService.UpdateAsync(userId, recipeId, ratingDTO);

                if (updatedRating == null)
                {
                    _logger.LogError(UpdateRatingNotFoundLogMessage, userId, recipeId);
                }

                return Ok(updatedRating);
            }
            catch (ValidationException exception)
            {
                _logger.LogError(FailedRatingUpdateLogMessage, exception.Errors);
                throw;
            }
        }
    }
}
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
    public class CommentController : ControllerBase
    {
        private const string FailedCommentCreationLogMessage = "Validation failed for create comment request with errors: {@ValidationErrors}.";
        private const string RecipeNotFoundToAddCommentLogMessage = "Recipe with Id: {RecipeId} not found to add the comment.";

        private readonly ICommentService _commentService;
        private readonly ILogger<CommentController> _logger;

        public CommentController(
            ICommentService commentService,
            ILogger<CommentController> logger)
        {
            _commentService = commentService;
            _logger = logger;
        }

        [HttpPost]
        [Route("{recipeId:int}/comments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddComment([FromRoute] int recipeId, [FromBody] CommentDTO commentDTO)
        {
            try
            {
                var userId = User.GetId();
                var comment = await _commentService.AddAsync(userId, recipeId, commentDTO);

                if (comment == null)
                {
                    _logger.LogError(RecipeNotFoundToAddCommentLogMessage, recipeId);
                }

                return Ok(comment);
            }
            catch (ValidationException exception)
            {
                _logger.LogError(FailedCommentCreationLogMessage, exception.Errors);
                throw;
            }
        }
    }
}
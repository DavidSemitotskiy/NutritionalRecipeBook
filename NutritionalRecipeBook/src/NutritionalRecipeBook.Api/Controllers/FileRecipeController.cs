using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using NutritionalRecipeBook.Api.Extensions;
using NutritionalRecipeBook.Application.Interfaces;

namespace NutritionalRecipeBook.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class FileRecipeController : ControllerBase
    {
        private const string FailedRecipeImportLogMessage = "Validation failed for import recipe request with errors: {@ValidationErrors}.";

        private readonly IExportRecipesService _exportRecipesService;
        private readonly IImportRecipesService _importRecipesService;
        private readonly ILogger<FileRecipeController> _logger;

        public FileRecipeController(
            IExportRecipesService exportRecipesService,
            IImportRecipesService importRecipesService,
            ILogger<FileRecipeController> logger)
        {
            _exportRecipesService = exportRecipesService;
            _importRecipesService = importRecipesService;
            _logger = logger;
        }

        [HttpPost]
        [Route("recipes/export")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult ExportRecipes([FromBody] IEnumerable<int> ids)
        {
            var bytes = _exportRecipesService.Export(ids);

            return File(bytes, MediaTypeNames.Application.Json);
        }

        [Authorize]
        [HttpPost]
        [Route("recipes/import")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ImportRecipes(IFormFile file)
        {
            try
            {
                var userId = User.GetId();
                using var stream = file.OpenReadStream();
                var recipes = await _importRecipesService.ImportAsync(userId, stream);

                return Ok(recipes);
            }
            catch (ValidationException exception) when (!exception.Errors.Any())
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            catch (ValidationException exception)
            {
                _logger.LogError(FailedRecipeImportLogMessage, exception.Errors);
                throw;
            }
        }
    }
}
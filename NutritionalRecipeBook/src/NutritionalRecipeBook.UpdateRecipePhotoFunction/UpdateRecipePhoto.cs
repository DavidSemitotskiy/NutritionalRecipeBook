using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using FluentValidation;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Exceptions;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Extensions;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Interfaces;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction
{
    public class UpdateRecipePhoto
    {
        private const string FailedUpdateRecipePhotoLogMessage = "Validation failed for update recipe photo request.";

        private readonly IUpdateRecipePhotoService _updateRecipePhotoService;
        private readonly ILogger<UpdateRecipePhoto> _logger;

        public UpdateRecipePhoto(
            IUpdateRecipePhotoService updateRecipePhotoService,
            ILogger<UpdateRecipePhoto> logger)
        {
            _updateRecipePhotoService = updateRecipePhotoService;
            _logger = logger;
        }

        [Function(nameof(UpdateRecipePhoto))]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "put", Route = "recipe/photo/update")] HttpRequest request)
        {
            try
            {
                var formCollection = await request.ReadFormAsync();
                var updateRecipePhotoContract = formCollection.ToUpdateRecipePhotoContract();
                var updatedPhotoUri = await _updateRecipePhotoService.UpdateAsync(updateRecipePhotoContract);

                return new OkObjectResult(updatedPhotoUri);
            }
            catch (ValidationException)
            {
                _logger.LogError(FailedUpdateRecipePhotoLogMessage);
                throw;
            }
            catch (UpdateRecipePhotoException exception)
            {
                _logger.LogError(exception.Message);
                throw;
            }
        }
    }
}
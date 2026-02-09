using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Utils;

namespace NutritionalRecipeBook.Application.Services
{
    public class MultimediaService : IMultimediaService
    {
        private const string UpdatePhotoFunctionErrorLogMessage = "Failed to update the recipe photo. Previous name: {PreviousName}, Photo details: {@Photo}.";

        private readonly IUpdatePhotoFunctionService _updatePhotoFunctionService;
        private readonly BlobStorageOptions _blobStorageOptions;
        private readonly ILogger<MultimediaService> _logger;

        public MultimediaService(
            IUpdatePhotoFunctionService updatePhotoFunctionService,
            IOptions<BlobStorageOptions> options,
            ILogger<MultimediaService> logger)
        {
            _updatePhotoFunctionService = updatePhotoFunctionService;
            _blobStorageOptions = options.Value;
            _logger = logger;
        }

        public void AddPhotoLink(IEnumerable<Recipe> recipes)
        {
            var recipesWithPhoto = recipes.Where(recipe => recipe.PhotoFileName != null);

            foreach (var recipe in recipesWithPhoto)
            {
                recipe.PhotoFileName = $"{_blobStorageOptions.Uri}/{_blobStorageOptions.PhotosContainer}/{recipe.PhotoFileName}";
            }
        }

        public async Task<string> UpdateRecipePhotoAsync(string previousName, MultimediaFile photo)
        {
            if (photo == null && previousName == null)
            {
                return null;
            }

            if (previousName == photo?.GetFullName())
            {
                return previousName;
            }

            try
            {
                return await _updatePhotoFunctionService.UpdateAsync(previousName, photo);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, UpdatePhotoFunctionErrorLogMessage, previousName, photo);

                return null;
            }
        }
    }
}
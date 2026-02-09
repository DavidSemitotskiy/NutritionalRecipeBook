using Microsoft.Extensions.Options;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Utils;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Services
{
    public class MultimediaService : IMultimediaService
    {
        private readonly IGuid _guid;
        private readonly ImageStorageOptions _imageStorageOptions;

        public MultimediaService(IGuid guid, IOptions<ImageStorageOptions> options)
        {
            _guid = guid;
            _imageStorageOptions = options.Value;
        }

        public void AddPhotoLink(IEnumerable<Recipe> recipes)
        {
            var recipesWithPhoto = recipes.Where(recipe => recipe.PhotoFileName != null);

            foreach (var recipe in recipesWithPhoto)
            {
                recipe.PhotoFileName = $"{_imageStorageOptions.Url}/{recipe.PhotoFileName}.jpg";
            }
        }

        public string GenerateFileName(string name)
        {
            if (name == null)
            {
                return null;
            }

            return _guid.NewGuid().ToString();
        }

        public string GetFileName(string previousFileName, string previousName, string newName)
        {
            var fileName = previousName == newName ? previousFileName : GenerateFileName(newName);

            return fileName;
        }
    }
}
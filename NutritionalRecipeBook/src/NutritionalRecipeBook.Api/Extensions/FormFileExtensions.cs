using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Api.Extensions
{
    public static class FormFileExtensions
    {
        public static MultimediaFile ToMultimediaFile(this IFormFile formFile)
        {
            var fileName = Path.GetFileNameWithoutExtension(formFile.FileName);
            var extension = Path.GetExtension(formFile.FileName);

            return new MultimediaFile
            {
                Content = formFile.OpenReadStream(),
                Name = fileName,
                ContentType = formFile.ContentType,
                Extension = extension
            };
        }
    }
}
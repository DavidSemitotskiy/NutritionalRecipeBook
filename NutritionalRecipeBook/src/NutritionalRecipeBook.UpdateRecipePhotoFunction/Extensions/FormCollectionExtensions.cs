using Microsoft.AspNetCore.Http;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Contracts;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Extensions
{
    public static class FormCollectionExtensions
    {
        private const string PhotoFormProperty = "photo";
        private const string PreviousNameFormProperty = "previousName";

        public static UpdateRecipePhotoContract ToUpdateRecipePhotoContract(this IFormCollection formCollection)
        {
            var photo = formCollection.Files[PhotoFormProperty];
            var previousPhotoName = formCollection[PreviousNameFormProperty];

            return new UpdateRecipePhotoContract
            {
                Photo = photo,
                PreviousPhotoName = previousPhotoName,
            };
        }
    }
}
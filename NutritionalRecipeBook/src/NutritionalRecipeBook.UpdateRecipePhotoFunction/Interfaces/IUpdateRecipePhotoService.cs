using NutritionalRecipeBook.UpdateRecipePhotoFunction.Contracts;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Interfaces
{
    public interface IUpdateRecipePhotoService
    {
        public Task<string> UpdateAsync(UpdateRecipePhotoContract updateRecipePhotoContract);
    }
}
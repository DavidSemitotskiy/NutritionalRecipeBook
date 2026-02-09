using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IImportRecipesService
    {
        public Task<IEnumerable<Recipe>> ImportAsync(string userId, Stream stream);
    }
}
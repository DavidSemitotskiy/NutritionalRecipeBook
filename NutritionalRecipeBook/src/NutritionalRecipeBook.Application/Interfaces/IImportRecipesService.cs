using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IImportRecipesService
    {
        public Task<IEnumerable<Recipe>> ImportAsync(int userId, Stream stream);
    }
}
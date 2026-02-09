using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IRecipeConverter
    {
        public string Serialize(IEnumerable<Recipe> recipes);

        public Task<IEnumerable<RecipeDTO>> DeserializeAsync(Stream stream);
    }
}
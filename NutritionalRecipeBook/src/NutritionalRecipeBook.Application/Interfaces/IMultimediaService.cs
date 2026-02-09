using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IMultimediaService
    {
        public void AddPhotoLink(IEnumerable<Recipe> recipes);

        public Task<string> UpdateRecipePhotoAsync(string previousName, MultimediaFile photo);
    }
}
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IMultimediaService
    {
        public void AddPhotoLink(IEnumerable<Recipe> recipes);

        public string GenerateFileName(string name);

        public string GetFileName(string previousFileName, string previousName, string newName);
    }
}
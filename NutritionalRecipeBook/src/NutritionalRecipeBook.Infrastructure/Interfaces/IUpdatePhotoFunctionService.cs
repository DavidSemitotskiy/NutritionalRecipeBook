using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface IUpdatePhotoFunctionService
    {
        public Task<string> UpdateAsync(string previousName, MultimediaFile photo);
    }
}
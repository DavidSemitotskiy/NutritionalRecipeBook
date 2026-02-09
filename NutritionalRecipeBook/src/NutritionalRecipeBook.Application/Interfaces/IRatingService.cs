using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IRatingService
    {
        public Task<Rating> AddAsync(int userId, int recipeId, RatingDTO ratingDTO);

        public Task<Rating> UpdateAsync(int userId, int recipeId, RatingDTO ratingDTO);
    }
}
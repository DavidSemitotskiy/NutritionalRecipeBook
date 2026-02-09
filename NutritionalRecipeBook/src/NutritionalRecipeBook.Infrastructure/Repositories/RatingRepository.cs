using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Exceptions;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Services;

namespace NutritionalRecipeBook.Infrastructure.Repositories
{
    public class RatingRepository : GenericRepository<Rating>, IRatingRepository
    {
        public RatingRepository(ApplicationContext applicationContext) : base(applicationContext)
        {
        }

        public override Rating Add(Rating rating)
        {
            var existingRating = Find(rating.UserId, rating.RecipeId);

            if (existingRating != null)
            {
                throw new RatingAlreadyExistsException();
            }

            return base.Add(rating);
        }

        public Rating Find(string userId, int recipeId)
        {
            var rating = _entities.FirstOrDefault(rating =>
                rating.UserId.ToLower() == userId.ToLower() &&
                rating.RecipeId == recipeId);

            return rating;
        }
    }
}
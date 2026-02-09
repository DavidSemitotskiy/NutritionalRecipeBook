using Dapper;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Exceptions;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Resources.Scripts.Rating;

namespace NutritionalRecipeBook.Infrastructure.Repositories
{
    public class DapperRatingRepository : IRatingRepository
    {
        private readonly IConnectionFactory _connectionFactory;

        public DapperRatingRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public Rating Add(Rating rating)
        {
            var existingRating = Find(rating.UserId, rating.RecipeId);

            if (existingRating != null)
            {
                throw new RatingAlreadyExistsException();
            }

            using var connection = _connectionFactory.Create();
            var ratingId = connection.QuerySingle<int>(RatingScripts.Insert, rating);
            rating.Id = ratingId;

            return rating;
        }

        public Rating Delete(Rating rating)
        {
            using var connection = _connectionFactory.Create();
            connection.Execute(RatingScripts.Delete, rating);

            return rating;
        }

        public Rating Find(string userId, int recipeId)
        {
            using var connection = _connectionFactory.Create();

            return connection.QueryFirstOrDefault<Rating>(RatingScripts.Find, new
            {
                UserId = userId,
                RecipeId = recipeId
            });
        }

        public IEnumerable<Rating> GetAll()
        {
            using var connection = _connectionFactory.Create();

            return connection.Query<Rating>(RatingScripts.GetAll);
        }

        public Rating GetById(int id)
        {
            using var connection = _connectionFactory.Create();

            return connection.QueryFirstOrDefault<Rating>(RatingScripts.GetById, new
            {
                Id = id
            });
        }

        public Rating Update(Rating rating)
        {
            using var connection = _connectionFactory.Create();
            connection.Execute(RatingScripts.Update, rating);

            return rating;
        }
    }
}
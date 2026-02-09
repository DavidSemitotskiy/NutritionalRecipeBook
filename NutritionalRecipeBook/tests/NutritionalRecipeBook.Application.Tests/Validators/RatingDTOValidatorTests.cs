using FluentValidation.TestHelper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Validators;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Tests.Validators
{
    public class RatingDTOValidatorTests
    {
        private readonly RatingDTOValidator _systemUnderTest;

        public RatingDTOValidatorTests()
        {
            _systemUnderTest = new RatingDTOValidator();
        }

        [Theory]
        [MemberData(nameof(GetValidRatingDTOs))]
        public void Validate_ShouldNotHaveAnyValidationErrors_WhenRatingDTOIsValid(RatingDTO ratingDTO)
        {
            // Arrange
            // Act
            var actualResult = _systemUnderTest.TestValidate(ratingDTO);

            // Assert
            actualResult.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(6)]
        public void Validate_ShouldHaveValidationError_WhenScoreNotInclusiveBetween0And5(short score)
        {
            // Arrange
            var ratingDTO = new RatingDTO
            {
                Score = score
            };

            var expectedValidationErrorMessage = $"'Score' must be between 0 and {ColumnConfigurationConstants.ScoreMaxLength}. You entered {ratingDTO.Score}.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(ratingDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(ratingDTO => ratingDTO.Score).WithErrorMessage(expectedValidationErrorMessage);
        }

        public static IEnumerable<object[]> GetValidRatingDTOs()
        {
            yield return new object[]
            {
                new RatingDTO
                {
                    Score = 0
                }
            };

            yield return new object[]
            {
                new RatingDTO
                {
                    Score = 1
                }
            };

            yield return new object[]
            {
                new RatingDTO
                {
                    Score = 2
                }
            };

            yield return new object[]
            {
                new RatingDTO
                {
                    Score = 3
                }
            };

            yield return new object[]
            {
                new RatingDTO
                {
                    Score = 4
                }
            };

            yield return new object[]
            {
                new RatingDTO
                {
                    Score = 5
                }
            };
        }
    }
}
using FluentValidation.TestHelper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Validators;
using NutritionalRecipeBook.Domain.Enums;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Tests.Validators
{
    public class RecipeIngredientDTOValidatorTests
    {
        private readonly RecipeIngredientDTOValidator _systemUnderTest;

        public RecipeIngredientDTOValidatorTests()
        {
            _systemUnderTest = new RecipeIngredientDTOValidator();
        }

        [Theory]
        [MemberData(nameof(GetValidRecipeIngredientDTOs))]
        public void Validate_ShouldNotHaveAnyValidationErrors_WhenRecipeIngredientDTOIsValid(RecipeIngredientDTO recipeIngredientDTO)
        {
            // Arrange
            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeIngredientDTO);

            // Assert
            actualResult.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-2)]
        public void Validate_ShouldHaveValidationError_WhenIdLessThanOrEquals0(int id)
        {
            var expectedValidationErrorMessage = "'Id' must be greater than '0'.";
            var recipeIngredientDTO = new RecipeIngredientDTO
            {
                Id = id
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeIngredientDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeIngredientDTO => recipeIngredientDTO.Id).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Validate_ShouldHaveValidationError_WhenRecipeIdLessThanOrEquals0(int recipeId)
        {
            var expectedValidationErrorMessage = "'Recipe Id' must be greater than '0'.";
            var recipeIngredientDTO = new RecipeIngredientDTO
            {
                RecipeId = recipeId
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeIngredientDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeIngredientDTO => recipeIngredientDTO.RecipeId).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyIngredientName()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Ingredient Name' must not be empty.";
            var recipeIngredientDTO = new RecipeIngredientDTO
            {
                IngredientName = ""
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeIngredientDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeIngredientDTO => recipeIngredientDTO.IngredientName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenIngredientNameLengthExceedsMaxLength()
        {
            // Arrange
            var recipeIngredientDTO = new RecipeIngredientDTO
            {
                IngredientName = "fakeIngredientNameeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"
            };

            var expectedValidationErrorMessage = $"The length of 'Ingredient Name' must be {ColumnConfigurationConstants.IngredientNameMaxLength} characters or fewer. You entered {recipeIngredientDTO.IngredientName.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeIngredientDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeIngredientDTO => recipeIngredientDTO.IngredientName).WithErrorMessage(expectedValidationErrorMessage);
        }


        [Theory]
        [InlineData(0)]
        [InlineData(-3.2)]
        public void Validate_ShouldHaveValidationError_WhenQuantityLessThanOrEquals0(float quantity)
        {
            // Arrange
            var expectedValidationErrorMessage = "'Quantity' must be greater than '0'.";
            var recipeIngredientDTO = new RecipeIngredientDTO
            {
                Quantity = quantity
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeIngredientDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeIngredientDTO => recipeIngredientDTO.Quantity).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Theory]
        [InlineData((Measurement)45)]
        [InlineData((Measurement)(-31))]
        public void Validate_ShouldHaveValidationError_WhenMeasurementIsNotInEnum(Measurement measurement)
        {
            // Arrange
            var expectedValidationErrorMessage = $"'Measurement' has a range of values which does not include '{measurement}'.";
            var recipeIngredientDTO = new RecipeIngredientDTO
            {
                Measurement = measurement
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeIngredientDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeIngredientDTO => recipeIngredientDTO.Measurement).WithErrorMessage(expectedValidationErrorMessage);
        }

        public static IEnumerable<object[]> GetValidRecipeIngredientDTOs()
        {
            yield return new object[]
            {
                new RecipeIngredientDTO
                {
                    Id = 1,
                    RecipeId = 1,
                    IngredientName = "fakeIngredientName",
                    Quantity = 23,
                    Measurement = Measurement.G
                }
            };

            yield return new object[]
            {
                new RecipeIngredientDTO
                {
                    Id = null,
                    RecipeId = null,
                    IngredientName = "fakeIngredientName",
                    Quantity = 12,
                    Measurement = Measurement.Cup
                }
            };
        }
    }
}
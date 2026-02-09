using FluentValidation.TestHelper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Validators;

namespace NutritionalRecipeBook.Application.Tests.Validators
{
    public class RecipeDTOsValidatorTests
    {
        private readonly RecipeDTOsValidator _systemUnderTest;

        public RecipeDTOsValidatorTests()
        {
            _systemUnderTest = new RecipeDTOsValidator();
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyRecipeDTOsCollection()
        {
            // Arrange
            var propertyName = "Recipes";
            var expectedValidationErrorMessage = "'Recipes' must not be empty.";
            var recipeDTOs = new List<RecipeDTO>();

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTOs);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(propertyName).WithErrorMessage(expectedValidationErrorMessage);
        }
    }
}
using FluentValidation.TestHelper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Validators;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Tests.Validators
{
    public class CookingStepDTOValidatorTests
    {
        private readonly CookingStepDTOValidator _systemUnderTest;

        public CookingStepDTOValidatorTests()
        {
            _systemUnderTest = new CookingStepDTOValidator();
        }

        [Theory]
        [MemberData(nameof(GetValidCookingStepDTOs))]
        public void Validate_ShouldNotHaveAnyValidationErrors_WhenCookingStepDTOIsValid(CookingStepDTO cookingStepDTO)
        {
            // Arrange
            // Act
            var actualResult = _systemUnderTest.TestValidate(cookingStepDTO);

            // Assert
            actualResult.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-43)]
        public void Validate_ShouldHaveValidationError_WhenIdLessThanOrEquals0(int id)
        {
            var expectedValidationErrorMessage = "'Id' must be greater than '0'.";
            var cookingStepDTO = new CookingStepDTO
            {
                Id = id
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(cookingStepDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(cookingStepDTO => cookingStepDTO.Id).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_ShouldHaveValidationError_WhenRecipeIdLessThanOrEquals0(int recipeId)
        {
            var expectedValidationErrorMessage = "'Recipe Id' must be greater than '0'.";
            var cookingStepDTO = new CookingStepDTO
            {
                RecipeId = recipeId
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(cookingStepDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(cookingStepDTO => cookingStepDTO.RecipeId).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyInstruction()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Instruction' must not be empty.";
            var cookingStepDTO = new CookingStepDTO
            {
                Instruction = ""
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(cookingStepDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(cookingStepDTO => cookingStepDTO.Instruction).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenInstructionLengthExceedsMaxLength()
        {
            // Arrange
            var cookingStepDTO = new CookingStepDTO
            {
                Instruction = "fakeIntructionnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnn"
            };

            var expectedValidationErrorMessage = $"The length of 'Instruction' must be {ColumnConfigurationConstants.InstructionMaxLength} characters or fewer. You entered {cookingStepDTO.Instruction.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(cookingStepDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(cookingStepDTO => cookingStepDTO.Instruction).WithErrorMessage(expectedValidationErrorMessage);
        }


        [Theory]
        [InlineData(0)]
        [InlineData(-23)]
        public void Validate_ShouldHaveValidationError_WhenStepOrderLessThanOrEquals0(short stepOrder)
        {
            // Arrange
            var expectedValidationErrorMessage = "'Step Order' must be greater than '0'.";
            var cookingStepDTO = new CookingStepDTO
            {
                StepOrder = stepOrder
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(cookingStepDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(cookingStepDTO => cookingStepDTO.StepOrder).WithErrorMessage(expectedValidationErrorMessage);
        }

        public static IEnumerable<object[]> GetValidCookingStepDTOs()
        {
            yield return new object[]
            {
                new CookingStepDTO
                {
                    Id = 1,
                    RecipeId = 1,
                    Instruction = "fakeInstruction",
                    StepOrder = 1
                }
            };

            yield return new object[]
            {
                new CookingStepDTO
                {
                    Id = null,
                    RecipeId = null,
                    Instruction = "fakeInstruction",
                    StepOrder = 2
                }
            };
        }
    }
}
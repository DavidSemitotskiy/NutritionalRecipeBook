using FluentValidation.TestHelper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Validators;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Tests.Validators
{
    public class RecipeDTOValidatorTests
    {
        private readonly RecipeDTOValidator _systemUnderTest;

        public RecipeDTOValidatorTests()
        {
            _systemUnderTest = new RecipeDTOValidator();
        }

        [Theory]
        [MemberData(nameof(GetValidRecipeDTOs))]
        public void Validate_ShouldNotHaveAnyValidationErrors_WhenRecipeDTOIsValid(RecipeDTO recipeDTO)
        {
            // Arrange
            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyRecipeName()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Recipe Name' must not be empty.";
            var recipeDTO = new RecipeDTO();

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.RecipeName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenRecipeNameLengthExceedsMaxLength()
        {
            // Arrange
            var recipeDTO = new RecipeDTO
            {
                RecipeName = "fakeRecipeNameeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"
            };

            var expectedValidationErrorMessage = $"The length of 'Recipe Name' must be {ColumnConfigurationConstants.RecipeNameMaxLength} characters or fewer. You entered {recipeDTO.RecipeName.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.RecipeName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyDescription()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Description' must not be empty.";
            var recipeDTO = new RecipeDTO
            {
                Description = ""
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.Description).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenDescriptionLengthExceedsMaxLength()
        {
            // Arrange
            var recipeDTO = new RecipeDTO
            {
                Description = "fakeDescriptionnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnn"
            };

            var expectedValidationErrorMessage = $"The length of 'Description' must be {ColumnConfigurationConstants.DescriptionMaxLength} characters or fewer. You entered {recipeDTO.Description.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.Description).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyCategory()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Category' must not be empty.";
            var recipeDTO = new RecipeDTO
            {
                Category = ""
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.Category).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenCategoryLengthExceedsMaxLength()
        {
            // Arrange
            var recipeDTO = new RecipeDTO
            {
                Category = "fakeCategoryyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyy"
            };

            var expectedValidationErrorMessage = $"The length of 'Category' must be {ColumnConfigurationConstants.CategoryMaxLength} characters or fewer. You entered {recipeDTO.Category.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.Category).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyPreparation()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Preparation' must not be empty.";
            var recipeDTO = new RecipeDTO
            {
                Preparation = ""
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.Preparation).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenPreparationLengthExceedsMaxLength()
        {
            // Arrange
            var recipeDTO = new RecipeDTO
            {
                Preparation = "fakePreparationnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnn"
            };

            var expectedValidationErrorMessage = $"The length of 'Preparation' must be {ColumnConfigurationConstants.PreparationMaxLength} characters or fewer. You entered {recipeDTO.Preparation.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.Preparation).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyPhotoName()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Photo Name' must not be empty.";
            var recipeDTO = new RecipeDTO
            {
                PhotoName = ""
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.PhotoName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenPhotoNameLengthExceedsMaxLength()
        {
            // Arrange
            var recipeDTO = new RecipeDTO
            {
                PhotoName = "fakePhotoNameeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"
            };

            var expectedValidationErrorMessage = $"The length of 'Photo Name' must be {ColumnConfigurationConstants.PhotoNameMaxLength} characters or fewer. You entered {recipeDTO.PhotoName.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.PhotoName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyVideoTutorialName()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Video Tutorial Name' must not be empty.";
            var recipeDTO = new RecipeDTO
            {
                VideoTutorialName = ""
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.VideoTutorialName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenVideoTutorialNameLengthExceedsMaxLength()
        {
            // Arrange
            var recipeDTO = new RecipeDTO
            {
                VideoTutorialName = "fakeVideoTutorialNameeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"
            };

            var expectedValidationErrorMessage = $"The length of 'Video Tutorial Name' must be {ColumnConfigurationConstants.VideoTutorialNameMaxLength} characters or fewer. You entered {recipeDTO.VideoTutorialName.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.VideoTutorialName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-12)]
        public void Validate_ShouldHaveValidationError_WhenTotalCookingTimeLessThanOrEquals0(short totalCookingTime)
        {
            // Arrange
            var expectedValidationErrorMessage = "'Total Cooking Time' must be greater than '0'.";
            var recipeDTO = new RecipeDTO
            {
                TotalCookingTime = totalCookingTime
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.TotalCookingTime).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-32)]
        public void Validate_ShouldHaveValidationError_WhenServingSizeLessThanOrEquals0(short servingSize)
        {
            // Arrange
            var expectedValidationErrorMessage = "'Serving Size' must be greater than '0'.";
            var recipeDTO = new RecipeDTO
            {
                ServingSize = servingSize
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.ServingSize).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyRecipeIngredients()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Recipe Ingredients' must not be empty.";
            var recipeDTO = new RecipeDTO
            {
                RecipeIngredients = new List<RecipeIngredientDTO>()
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.RecipeIngredients).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyCookingSteps()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Cooking Steps' must not be empty.";
            var recipeDTO = new RecipeDTO
            {
                CookingSteps = new List<CookingStepDTO>()
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(recipeDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(recipeDTO => recipeDTO.CookingSteps).WithErrorMessage(expectedValidationErrorMessage);
        }

        public static IEnumerable<object[]> GetValidRecipeDTOs()
        {
            yield return new object[]
            {
                new RecipeDTO
                {
                    Category = "fakeCategory",
                    Preparation = "fakePreparation",
                    RecipeName = "fakeRecipeName",
                    Description = "fakeDescription",
                    ServingSize = 2,
                    TotalCookingTime = 21,
                    PhotoName = "fakePhotoName",
                    VideoTutorialName = "fakeVideoTutorialName",
                    CookingSteps = null,
                    RecipeIngredients = null
                }
            };

            yield return new object[]
            {
                new RecipeDTO
                {
                    RecipeName = "fakeRecipeName",
                    Category = null,
                    Description = null,
                    Preparation = null,
                    ServingSize = null,
                    TotalCookingTime = null,
                    PhotoName = null,
                    VideoTutorialName = null,
                    CookingSteps = null,
                    RecipeIngredients = null
                }
            };
        }
    }
}
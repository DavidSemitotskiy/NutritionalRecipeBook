using FluentValidation.TestHelper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Validators;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Tests.Validators
{
    public class CommentDTOValidatorTests
    {
        private readonly CommentDTOValidator _systemUnderTest;

        public CommentDTOValidatorTests()
        {
            _systemUnderTest = new CommentDTOValidator();
        }

        [Theory]
        [MemberData(nameof(GetValidCommentDTOs))]
        public void Validate_ShouldNotHaveAnyValidationErrors_WhenCommentDTOIsValid(CommentDTO commentDTO)
        {
            // Arrange
            // Act
            var actualResult = _systemUnderTest.TestValidate(commentDTO);

            // Assert
            actualResult.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyContent()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Content' must not be empty.";
            var commentDTO = new CommentDTO
            {
                Content = ""
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(commentDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(commentDTO => commentDTO.Content).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenContentLengthExceedsMaxLength()
        {
            // Arrange
            var commentDTO = new CommentDTO
            {
                Content = "fakeContentttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttt"
            };

            var expectedValidationErrorMessage = $"The length of 'Content' must be {ColumnConfigurationConstants.ContentMaxLength} characters or fewer. You entered {commentDTO.Content.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(commentDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(commentDTO => commentDTO.Content).WithErrorMessage(expectedValidationErrorMessage);
        }

        public static IEnumerable<object[]> GetValidCommentDTOs()
        {
            yield return new object[]
            {
                new CommentDTO
                {
                    Content = "fakeContent1"
                }
            };

            yield return new object[]
            {
                new CommentDTO
                {
                    Content = "fakeContent2"
                }
            };
        }
    }
}
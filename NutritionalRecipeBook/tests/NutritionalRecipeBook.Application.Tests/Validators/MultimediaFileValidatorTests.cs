using FluentValidation.TestHelper;
using NutritionalRecipeBook.Application.Constants;
using NutritionalRecipeBook.Application.Validators;
using NutritionalRecipeBook.Domain.Constants;
using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Application.Tests.Validators
{
    public class MultimediaFileValidatorTests
    {
        private const short PhotoNameMaxLength = 256;
        private const string ContentType = "fakeContentType";
        private const string Extension = "fakeExtension";

        private readonly MultimediaFileValidator _systemUnderTest;

        public MultimediaFileValidatorTests()
        {
            _systemUnderTest = new MultimediaFileValidator(ContentType, Extension);
        }

        [Theory]
        [MemberData(nameof(GetValidMultimediaFiles))]
        public void Validate_ShouldNotHaveValidationError_WhenMultimediaFileIsValid(
            string contentType,
            string extension,
            MultimediaFile multimediaFile)
        {
            // Arrange
            var systemUnderTest = new MultimediaFileValidator(contentType, extension);

            // Act
            var actualResult = systemUnderTest.TestValidate(multimediaFile);

            // Assert
            actualResult.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyName()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Name' must not be empty.";
            var multimediaFile = new MultimediaFile();

            // Act
            var actualResult = _systemUnderTest.TestValidate(multimediaFile);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(multimediaFile => multimediaFile.Name).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenNameLengthExceedsMaxLength()
        {
            // Arrange
            var multimediaFile = new MultimediaFile
            {
                Name = "fakeNameeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"
            };

            var expectedValidationErrorMessage = $"The length of 'Name' must be {PhotoNameMaxLength} characters or fewer. You entered {multimediaFile.Name.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(multimediaFile);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(multimediaFile => multimediaFile.Name).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenNullContent()
        {
            // Arrange
            var multimediaFile = new MultimediaFile();
            var expectedValidationErrorMessage = "'Content' must not be empty.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(multimediaFile);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(multimediaFile => multimediaFile.Content).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenInvalidContentType()
        {
            // Arrange
            var expectedValidationErrorMessage = $"'Content Type' must be equal to '{ContentType}'.";
            var multimediaFile = new MultimediaFile
            {
                ContentType = "invalidContentType"
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(multimediaFile);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(multimediaFile => multimediaFile.ContentType).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenInvalidExtension()
        {
            // Arrange
            var expectedValidationErrorMessage = $"'Extension' must be equal to '{Extension}'.";
            var multimediaFile = new MultimediaFile
            {
                Extension = "invalidExtension"
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(multimediaFile);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(multimediaFile => multimediaFile.Extension).WithErrorMessage(expectedValidationErrorMessage);
        }

        public static IEnumerable<object[]> GetValidMultimediaFiles()
        {
            yield return new object[]
            {
                ContentTypeNames.Image,
                FileExtensions.Jpg,
                new MultimediaFile
                {
                    Content = new MemoryStream(),
                    ContentType = ContentTypeNames.Image,
                    Extension = FileExtensions.Jpg,
                    Name = "fakeName"
                }
            };

            yield return new object[]
            {
                "fakeContentType",
                "fakeFileExtension",
                new MultimediaFile
                {
                    Content = new MemoryStream(),
                    ContentType = "fakeContentType",
                    Extension = "fakeFileExtension",
                    Name = "fakeName"
                }
            };
        }
    }
}
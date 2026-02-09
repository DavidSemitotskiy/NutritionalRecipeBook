using FluentValidation.TestHelper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Validators;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Tests.Validators
{
    public class RegistrationDTOValidatorTests
    {
        private readonly RegistrationDTOValidator _systemUnderTest;

        public RegistrationDTOValidatorTests()
        {
            _systemUnderTest = new RegistrationDTOValidator();
        }

        [Fact]
        public void Validate_ShouldNotHaveAnyValidationErrors_WhenRegistrationDTOIsValid()
        {
            // Arrange
            var registrationDTO = new RegistrationDTO
            {
                Email = "fakeEmail@gmail.com",
                UserName = "fakeUserName",
                FirstName = "fakeFirstName",
                LastName = "fakeLastName"
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmailLengthExceedsMaxLength()
        {
            // Arrange
            var registrationDTO = new RegistrationDTO
            {
                Email = "fakeEmailllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllllll@gmail.com"
            };

            var expectedValidationErrorMessage = $"The length of 'Email' must be {ColumnConfigurationConstants.EmailMaxLength} characters or fewer. You entered {registrationDTO.Email.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(registrationDTO => registrationDTO.Email).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenUserNameLengthExceedsMaxLength()
        {
            // Arrange
            var registrationDTO = new RegistrationDTO
            {
                UserName = "fakeUserNameeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"
            };

            var expectedValidationErrorMessage = $"The length of 'User Name' must be {ColumnConfigurationConstants.UserNameMaxLength} characters or fewer. You entered {registrationDTO.UserName.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(registrationDTO => registrationDTO.UserName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenPasswordLengthExceedsMaxLength()
        {
            // Arrange
            var registrationDTO = new RegistrationDTO
            {
                Password = "fakePasswordddddddddddddddddddddddddddddddddddddddddddddddddddddddd"
            };

            var expectedValidationErrorMessage = $"The length of 'Password' must be {RegistrationDTOValidator.PasswordMaxLength} characters or fewer. You entered {registrationDTO.Password.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(registrationDTO => registrationDTO.Password).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyFirstName()
        {
            // Arrange
            var expectedValidationErrorMessage = "'First Name' must not be empty.";
            var registrationDTO = new RegistrationDTO();

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(registrationDTO => registrationDTO.FirstName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Theory]
        [InlineData("fakeFirstName1")]
        [InlineData("fakeFirs!tName")]
        [InlineData("_fakeFirstName")]
        [InlineData("fakeFirst@Name")]
        [InlineData("fakeFirst Name")]
        public void Validate_ShouldHaveValidationError_WhenFirstNameContainsNonAlphabeticCharacters(string firstName)
        {
            // Arrange
            var expectedValidationErrorMessage = "'First Name' should contain only alphabetic characters.";
            var registrationDTO = new RegistrationDTO
            {
                FirstName = firstName
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(registrationDTO => registrationDTO.FirstName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenFirstNameLengthExceedsMaxLength()
        {
            // Arrange
            var registrationDTO = new RegistrationDTO
            {
                FirstName = "fakeFirstNameeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"
            };

            var expectedValidationErrorMessage = $"The length of 'First Name' must be {ColumnConfigurationConstants.FirstNameMaxLength} characters or fewer. You entered {registrationDTO.FirstName.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(registrationDTO => registrationDTO.FirstName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenEmptyLastName()
        {
            // Arrange
            var expectedValidationErrorMessage = "'Last Name' must not be empty.";
            var registrationDTO = new RegistrationDTO();

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(registrationDTO => registrationDTO.LastName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Theory]
        [InlineData("fakeLastName1")]
        [InlineData("fakeLas!tName")]
        [InlineData("_fakeLastName")]
        [InlineData("fakeLast@Name")]
        [InlineData("fakeLast Name")]
        public void Validate_ShouldHaveValidationError_WhenLastNameContainsNonAlphabeticCharacters(string lastName)
        {
            // Arrange
            var expectedValidationErrorMessage = "'Last Name' should contain only alphabetic characters.";
            var registrationDTO = new RegistrationDTO
            {
                LastName = lastName
            };

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(registrationDTO => registrationDTO.LastName).WithErrorMessage(expectedValidationErrorMessage);
        }

        [Fact]
        public void Validate_ShouldHaveValidationError_WhenLastNameLengthExceedsMaxLength()
        {
            // Arrange
            var registrationDTO = new RegistrationDTO
            {
                LastName = "fakeLastNameeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"
            };

            var expectedValidationErrorMessage = $"The length of 'Last Name' must be {ColumnConfigurationConstants.LastNameMaxLength} characters or fewer. You entered {registrationDTO.LastName.Length} characters.";

            // Act
            var actualResult = _systemUnderTest.TestValidate(registrationDTO);

            // Assert
            actualResult.ShouldHaveValidationErrorFor(registrationDTO => registrationDTO.LastName).WithErrorMessage(expectedValidationErrorMessage);
        }
    }
}
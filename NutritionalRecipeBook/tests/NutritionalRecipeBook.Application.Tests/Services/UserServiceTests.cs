using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class UserServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IUserManager> _userManagerMock;
        private readonly Mock<IEmailSenderService> _emailSenderServiceMock;
        private readonly Mock<IValidator<RegistrationDTO>> _registrationDTOValidatorMock;
        private readonly UserService _systemUnderTest;

        public UserServiceTests()
        {
            _fixture = new Fixture();
            _mapperMock = new Mock<IMapper>();
            _userManagerMock = new Mock<IUserManager>();
            _emailSenderServiceMock = new Mock<IEmailSenderService>();
            _registrationDTOValidatorMock = new Mock<IValidator<RegistrationDTO>>();

            _systemUnderTest = new UserService(
                _mapperMock.Object,
                _userManagerMock.Object,
                _emailSenderServiceMock.Object,
                _registrationDTOValidatorMock.Object);
        }

        [Fact]
        public async Task GetByLoginAsync_ShouldNotFindByEmail_WhenUserFoundByName()
        {
            // Arrange
            var login = _fixture.Create<string>();
            var user = _fixture.Create<User>();

            _userManagerMock.Setup(userManager => userManager.FindByNameAsync(login)).ReturnsAsync(user);

            // Act
            var actualResult = await _systemUnderTest.GetByLoginAsync(login);

            // Assert
            actualResult.Should().NotBeNull();
            _userManagerMock.Verify(userManager => userManager.FindByNameAsync(login), Times.Once);
            _userManagerMock.Verify(userManager => userManager.FindByEmailAsync(login), Times.Never);
        }

        [Fact]
        public async Task GetByLoginAsync_ShouldFindByEmail_WhenUserNotFoundByName()
        {
            // Arrange
            var login = _fixture.Create<string>();
            var user = _fixture.Create<User>();

            _userManagerMock.Setup(userManager => userManager.FindByEmailAsync(login)).ReturnsAsync(user);

            // Act
            var actualResult = await _systemUnderTest.GetByLoginAsync(login);

            // Assert
            actualResult.Should().NotBeNull();
            _userManagerMock.Verify(userManager => userManager.FindByNameAsync(login), Times.Once);
            _userManagerMock.Verify(userManager => userManager.FindByEmailAsync(login), Times.Once);
        }

        [Fact]
        public async Task GetByLoginAsync_ShouldReturnNull_WhenUserNotFound()
        {
            // Arrange
            var login = _fixture.Create<string>();

            // Act
            var actualResult = await _systemUnderTest.GetByLoginAsync(login);

            // Assert
            actualResult.Should().BeNull();
        }

        [Fact]
        public async Task RegisterAsync_ShouldReturnFailedIdentityResult_WhenInvalidRegistrationDTO()
        {
            // Arrange
            var registrationDTO = _fixture.Create<RegistrationDTO>();
            var confirmEmailUrl = _fixture.Create<string>();
            var validationResult = new ValidationResult(_fixture.CreateMany<ValidationFailure>(2));
            var expectedIdentityResult = IdentityResult.Failed([
                new IdentityError
                {
                    Code = validationResult.Errors[0].ErrorCode,
                    Description = validationResult.Errors[0].ErrorMessage
                },
                new IdentityError {
                    Code = validationResult.Errors[1].ErrorCode,
                    Description = validationResult.Errors[1].ErrorMessage
                }
            ]);

            _registrationDTOValidatorMock.Setup(validator => validator.Validate(registrationDTO)).Returns(validationResult);

            // Act
            var actualResult = await _systemUnderTest.RegisterAsync(registrationDTO, confirmEmailUrl);

            // Assert
            actualResult.Should().BeEquivalentTo(expectedIdentityResult);
        }

        [Fact]
        public async Task RegisterAsync_ShouldReturnFailedIdentityResultWithoutSendingConfirmationEmail_WhenUserCreationFailed()
        {
            // Arrange
            var expectedResult = IdentityResult.Failed();
            var confirmEmailUrl = _fixture.Create<string>();
            var validationResult = new ValidationResult();
            var registrationDTO = _fixture.Create<RegistrationDTO>();
            var user = _fixture.Create<User>();

            _registrationDTOValidatorMock.Setup(validator => validator.Validate(registrationDTO)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<User>(registrationDTO)).Returns(user);
            _userManagerMock.Setup(userManager => userManager.CreateAsync(user, registrationDTO.Password)).ReturnsAsync(expectedResult);

            // Act
            var actualResult = await _systemUnderTest.RegisterAsync(registrationDTO, confirmEmailUrl);

            // Assert
            actualResult.Should().Be(expectedResult);
            _emailSenderServiceMock.Verify(emailSenderService => emailSenderService.SendConfirmationEmailAsync(user.Email, It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_ShouldSendConfirmationEmail_WhenUserCreationSucceeded()
        {
            // Arrange
            var token = _fixture.Create<string>();
            var confirmEmailUrl = _fixture.Create<string>();
            var validationResult = new ValidationResult();
            var registrationDTO = _fixture.Create<RegistrationDTO>();
            var user = _fixture.Create<User>();

            var expectedResult = IdentityResult.Success;
            var expectedConfirmationLink = $"{confirmEmailUrl}?token={token}&login={user.UserName}";

            _registrationDTOValidatorMock.Setup(validator => validator.Validate(registrationDTO)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<User>(registrationDTO)).Returns(user);
            _userManagerMock.Setup(userManager => userManager.CreateAsync(user, registrationDTO.Password)).ReturnsAsync(expectedResult);
            _userManagerMock.Setup(userManager => userManager.GenerateEmailConfirmationTokenAsync(user)).ReturnsAsync(token);

            // Act
            var actualResult = await _systemUnderTest.RegisterAsync(registrationDTO, confirmEmailUrl);

            // Assert
            actualResult.Should().Be(expectedResult);
            _emailSenderServiceMock.Verify(emailSenderService => emailSenderService.SendConfirmationEmailAsync(user.Email, expectedConfirmationLink), Times.Once);
        }

        [Fact]
        public async Task ConfirmEmailAsync_ShouldReturnFailedIdentityResult_WhenUserNotFoundByLogin()
        {
            // Arrange
            var token = _fixture.Create<string>();
            var login = _fixture.Create<string>();
            var expectedResult = IdentityResult.Failed(new IdentityError
            {
                Code = "InvalidUser",
                Description = "Invalid user."
            });

            // Act
            var actualResult = await _systemUnderTest.ConfirmEmailAsync(token, login);

            // Assert
            actualResult.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public async Task ConfirmEmailAsync_ShouldConfirmEmail_WhenUserFoundByLogin()
        {
            // Arrange
            var token = _fixture.Create<string>();
            var login = _fixture.Create<string>();
            var user = _fixture.Create<User>();

            var expectedResult = IdentityResult.Success;

            _userManagerMock.Setup(userManager => userManager.FindByNameAsync(login)).ReturnsAsync(user);
            _userManagerMock.Setup(userManager => userManager.ConfirmEmailAsync(user, token)).ReturnsAsync(expectedResult);

            // Act
            var actualResult = await _systemUnderTest.ConfirmEmailAsync(token, login);

            // Assert
            actualResult.Should().Be(expectedResult);
            _userManagerMock.Verify(userManager => userManager.ConfirmEmailAsync(user, token), Times.Once);
        }

        [Fact]
        public async Task GetInfoAsync_ShouldReturnUserInfo_WhenClaimsPrincipalPassed()
        {
            // Arrange
            var claimsPrincipal = _fixture.Create<ClaimsPrincipal>();
            var user = _fixture.Create<User>();
            var userDTO = _fixture.Create<UserDTO>();

            _userManagerMock.Setup(userManager => userManager.GetUserAsync(claimsPrincipal)).ReturnsAsync(user);
            _mapperMock.Setup(mapper => mapper.Map<UserDTO>(user)).Returns(userDTO);

            // Act
            var actualResult = await _systemUnderTest.GetInfoAsync(claimsPrincipal);

            // Assert
            actualResult.Should().Be(userDTO);
            _userManagerMock.Verify(userManager => userManager.GetUserAsync(claimsPrincipal), Times.Once);
        }
    }
}
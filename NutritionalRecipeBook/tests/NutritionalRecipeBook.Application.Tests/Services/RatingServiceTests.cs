using Microsoft.EntityFrameworkCore;
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Exceptions;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class RatingServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<IRatingRepository> _ratingRepositoryMock;
        private readonly Mock<IUnitOfWorkService> _unitOfWorkServiceMock;
        private readonly Mock<IValidator<RatingDTO>> _ratingDTOValidatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly RatingService _systemUnderTest;

        public RatingServiceTests()
        {
            _fixture = new Fixture();
            _ratingRepositoryMock = new Mock<IRatingRepository>();
            _unitOfWorkServiceMock = new Mock<IUnitOfWorkService>();
            _ratingDTOValidatorMock = new Mock<IValidator<RatingDTO>>();
            _mapperMock = new Mock<IMapper>();

            _systemUnderTest = new RatingService(
                _ratingRepositoryMock.Object,
                _unitOfWorkServiceMock.Object,
                _ratingDTOValidatorMock.Object,
                _mapperMock.Object);
        }

        [Fact]
        public async Task AddAsync_ShouldThrowValidationException_WhenInvalidRatingDTOPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var ratingDTO = _fixture.Create<RatingDTO>();
            var validationResult = _fixture.Create<ValidationResult>();

            _ratingDTOValidatorMock.Setup(ratingDTOValidator => ratingDTOValidator.Validate(ratingDTO)).Returns(validationResult);

            // Act
            var actual = () => _systemUnderTest.AddAsync(userId, recipeId, ratingDTO);

            // Assert
            var exception = await actual.Should().ThrowExactlyAsync<ValidationException>();
            exception.Which.Errors.Should().BeSameAs(validationResult.Errors);
        }

        [Fact]
        public async Task AddAsync_ShouldReturnNull_WhenDbUpdateExceptionThrown()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var ratingDTO = _fixture.Create<RatingDTO>();
            var validationResult = new ValidationResult();
            var rating = _fixture.Create<Rating>();
            var exception = _fixture.Create<DbUpdateException>();

            _ratingDTOValidatorMock.Setup(ratingDTOValidator => ratingDTOValidator.Validate(ratingDTO)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<Rating>(ratingDTO)).Returns(rating);
            _unitOfWorkServiceMock.Setup(unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(exception);

            // Act
            var actualResult = await _systemUnderTest.AddAsync(userId, recipeId, ratingDTO);

            // Assert
            actualResult.Should().BeNull();
        }

        [Fact]
        public async Task AddAsync_ShouldThrowValidationException_WhenRatingAlreadyExistsExceptionThrown()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var ratingDTO = _fixture.Create<RatingDTO>();
            var validationResult = new ValidationResult();
            var rating = _fixture.Create<Rating>();
            var exception = _fixture.Create<RatingAlreadyExistsException>();
            var expectedErrorMessage = "The rating creation failed because it already exists.";

            _ratingDTOValidatorMock.Setup(ratingDTOValidator => ratingDTOValidator.Validate(ratingDTO)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<Rating>(ratingDTO)).Returns(rating);
            _ratingRepositoryMock.Setup(ratingRepository => ratingRepository.Add(rating)).Throws(exception);

            // Act
            var actual = () => _systemUnderTest.AddAsync(userId, recipeId, ratingDTO);

            // Assert
            await actual.Should().ThrowExactlyAsync<ValidationException>().WithMessage(expectedErrorMessage);
        }

        [Fact]
        public async Task AddAsync_ShouldAddRating_WhenValidRatingDTOPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var ratingDTO = _fixture.Create<RatingDTO>();
            var validationResult = new ValidationResult();
            var rating = _fixture.Create<Rating>();

            _ratingDTOValidatorMock.Setup(ratingDTOValidator => ratingDTOValidator.Validate(ratingDTO)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<Rating>(ratingDTO)).Returns(rating);
            _ratingRepositoryMock.Setup(ratingRepository => ratingRepository.Add(rating)).Returns(rating);

            // Act
            var actualResult = await _systemUnderTest.AddAsync(userId, recipeId, ratingDTO);

            // Assert
            actualResult.Should().NotBeNull();
            actualResult.UserId.Should().Be(userId);
            actualResult.RecipeId.Should().Be(recipeId);

            _ratingRepositoryMock.Verify(ratingRepository => ratingRepository.Add(rating), Times.Once);
            _unitOfWorkServiceMock.Verify(unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowValidationException_WhenInvalidRatingDTOPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var ratingDTO = _fixture.Create<RatingDTO>();
            var validationResult = _fixture.Create<ValidationResult>();

            _ratingDTOValidatorMock.Setup(ratingDTOValidator => ratingDTOValidator.Validate(ratingDTO)).Returns(validationResult);

            // Act
            var actual = () => _systemUnderTest.AddAsync(userId, recipeId, ratingDTO);

            // Assert
            var exception = await actual.Should().ThrowExactlyAsync<ValidationException>();
            exception.Which.Errors.Should().BeSameAs(validationResult.Errors);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnNull_WhenRatingNotFound()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var ratingDTO = _fixture.Create<RatingDTO>();
            var validationResult = new ValidationResult();

            _ratingDTOValidatorMock.Setup(ratingDTOValidator => ratingDTOValidator.Validate(ratingDTO)).Returns(validationResult);

            // Act
            var actualResult = await _systemUnderTest.UpdateAsync(userId, recipeId, ratingDTO);

            // Assert
            actualResult.Should().BeNull();
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateRating_WhenRatingFound()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var ratingDTO = _fixture.Create<RatingDTO>();
            var validationResult = new ValidationResult();
            var rating = _fixture.Create<Rating>();

            _ratingDTOValidatorMock.Setup(ratingDTOValidator => ratingDTOValidator.Validate(ratingDTO)).Returns(validationResult);
            _ratingRepositoryMock.Setup(ratingRepository => ratingRepository.Find(userId, recipeId)).Returns(rating);
            _ratingRepositoryMock.Setup(ratingRepository => ratingRepository.Update(rating)).Returns(rating);

            // Act
            var actualResult = await _systemUnderTest.UpdateAsync(userId, recipeId, ratingDTO);

            // Assert
            actualResult.Score.Should().Be(ratingDTO.Score);

            _ratingRepositoryMock.Verify(ratingRepository => ratingRepository.Update(rating), Times.Once);
            _unitOfWorkServiceMock.Verify(unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
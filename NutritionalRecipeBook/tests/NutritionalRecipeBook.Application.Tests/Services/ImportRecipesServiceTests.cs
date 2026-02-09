using AutoFixture;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Newtonsoft.Json;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class ImportRecipesServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<IRecipeRepository> _recipeRepositoryMock;
        private readonly Mock<IRecipeConverter> _recipeConverterMock;
        private readonly Mock<IUnitOfWorkService> _unitOfWorkServiceMock;
        private readonly Mock<INutrientsService> _nutrientsServiceMock;
        private readonly Mock<IValidator<IEnumerable<RecipeDTO>>> _recipeDTOsValidatorMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly ImportRecipesService _systemUnderTest;

        public ImportRecipesServiceTests()
        {
            _fixture = new Fixture();
            _recipeRepositoryMock = new Mock<IRecipeRepository>();
            _recipeConverterMock = new Mock<IRecipeConverter>();
            _unitOfWorkServiceMock = new Mock<IUnitOfWorkService>();
            _nutrientsServiceMock = new Mock<INutrientsService>();
            _recipeDTOsValidatorMock = new Mock<IValidator<IEnumerable<RecipeDTO>>>();
            _mapperMock = new Mock<IMapper>();

            _systemUnderTest = new ImportRecipesService(
                _recipeRepositoryMock.Object,
                _recipeConverterMock.Object,
                _unitOfWorkServiceMock.Object,
                _nutrientsServiceMock.Object,
                _recipeDTOsValidatorMock.Object,
                _mapperMock.Object);
        }

        [Fact]
        public async Task ImportAsync_ShouldThrowValidationException_WhenJsonExceptionThrown()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            using var stream = new MemoryStream();
            var jsonException = _fixture.Create<JsonException>();
            var expectedErrorMessage = "Recipes import failed due to invalid JSON format.";

            _recipeConverterMock.Setup(recipeConverter => recipeConverter.DeserializeAsync(stream)).ThrowsAsync(jsonException);

            // Act
            var actual = () => _systemUnderTest.ImportAsync(userId, stream);

            // Assert
            await actual.Should().ThrowExactlyAsync<ValidationException>().WithMessage(expectedErrorMessage);
        }

        [Fact]
        public async Task ImportAsync_ShouldThrowValidationException_WhenDeserializedInvalidRecipeDTOs()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            using var stream = new MemoryStream();
            var validationResult = _fixture.Create<ValidationResult>();
            var recipeDTOs = _fixture
                .Build<RecipeDTO>()
                .With(recipeDTO => recipeDTO.Photo, (MultimediaFile)null)
                .CreateMany();

            _recipeConverterMock.Setup(recipeConverter => recipeConverter.DeserializeAsync(stream)).ReturnsAsync(recipeDTOs);
            _recipeDTOsValidatorMock.Setup(recipeDTOsValidator => recipeDTOsValidator.Validate(recipeDTOs)).Returns(validationResult);

            // Act
            var actual = () => _systemUnderTest.ImportAsync(userId, stream);

            // Assert
            var exception = await actual.Should().ThrowExactlyAsync<ValidationException>();
            exception.Which.Errors.Should().BeSameAs(validationResult.Errors);
        }

        [Fact]
        public async Task ImportAsync_ShouldAddDeserializedRecipesWithNutrientsAndExpectedUserId_WhenDeserializedValidRecipeDTOs()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            using var stream = new MemoryStream();
            var recipes = _fixture.CreateMany<Recipe>();
            var validationResult = new ValidationResult();
            var ingredients = recipes.SelectMany(recipe => recipe.RecipeIngredients);
            var recipeDTOs = _fixture
                .Build<RecipeDTO>()
                .With(recipeDTO => recipeDTO.Photo, (MultimediaFile)null)
                .CreateMany();

            _recipeConverterMock.Setup(recipeConverter => recipeConverter.DeserializeAsync(stream)).ReturnsAsync(recipeDTOs);
            _recipeDTOsValidatorMock.Setup(recipeDTOsValidator => recipeDTOsValidator.Validate(recipeDTOs)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<IEnumerable<Recipe>>(recipeDTOs)).Returns(recipes);
            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.Add(recipes)).Returns(recipes);

            // Act
            var actualResult = await _systemUnderTest.ImportAsync(userId, stream);

            // Assert
            actualResult.Should().OnlyContain(recipe => recipe.UserId == userId);
            _recipeConverterMock.Verify(recipeConverter => recipeConverter.DeserializeAsync(stream), Times.Once);
            _nutrientsServiceMock.Verify(nutrientsService => nutrientsService.AddNutrientsToIngredientsAsync(ingredients), Times.Once);
            _recipeRepositoryMock.Verify(recipeRepository => recipeRepository.Add(recipes), Times.Once);
            _unitOfWorkServiceMock.Verify(unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
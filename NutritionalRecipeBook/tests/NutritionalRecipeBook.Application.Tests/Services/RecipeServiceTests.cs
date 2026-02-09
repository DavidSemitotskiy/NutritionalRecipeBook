using AutoFixture;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Exceptions;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class RecipeServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<IRecipeRepository> _recipeRepositoryMock;
        private readonly Mock<IUnitOfWorkService> _unitOfWorkServiceMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IValidator<RecipeDTO>> _recipeDTOValidatorMock;
        private readonly Mock<INutrientsService> _nutrientsServiceMock;
        private readonly Mock<IMultimediaService> _multimediaServiceMock;
        private readonly RecipeService _systemUnderTest;

        public RecipeServiceTests()
        {
            _fixture = new Fixture();
            _recipeRepositoryMock = new Mock<IRecipeRepository>();
            _unitOfWorkServiceMock = new Mock<IUnitOfWorkService>();
            _mapperMock = new Mock<IMapper>();
            _recipeDTOValidatorMock = new Mock<IValidator<RecipeDTO>>();
            _nutrientsServiceMock = new Mock<INutrientsService>();
            _multimediaServiceMock = new Mock<IMultimediaService>();

            _systemUnderTest = new RecipeService(
                _recipeRepositoryMock.Object,
                _unitOfWorkServiceMock.Object,
                _mapperMock.Object,
                _recipeDTOValidatorMock.Object,
                _nutrientsServiceMock.Object,
                _multimediaServiceMock.Object);
        }

        [Fact]
        public void GetAll_ShouldReturnEmptyCollection_WhenRecipesNotFound()
        {
            // Arrange
            // Act
            var actualResult = _systemUnderTest.GetAll();

            // Assert
            actualResult.Should().BeEmpty();
        }

        [Fact]
        public void GetAll_ShouldAddPhotoLinks_WhenRecipesFound()
        {
            // Arrange
            var recipes = _fixture.CreateMany<Recipe>();

            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetAll()).Returns(recipes);

            // Act
            var actualResult = _systemUnderTest.GetAll();

            // Assert
            actualResult.Should().HaveCount(recipes.Count());
            _multimediaServiceMock.Verify(multimediaService => multimediaService.AddPhotoLink(recipes), Times.Once);
        }

        [Fact]
        public void GetById_ShouldReturnNullWithoutAddingPhotoLink_WhenRecipeNotFound()
        {
            // Arrange
            var id = _fixture.Create<int>();

            // Act
            var actualResult = _systemUnderTest.GetById(id);

            // Assert
            actualResult.Should().BeNull();

            _multimediaServiceMock.Verify(
                multimediaService => multimediaService.AddPhotoLink(It.IsAny<IEnumerable<Recipe>>()),
                Times.Never);
        }

        [Fact]
        public void GetById_ShouldReturnRecipeWithPhotoLink_WhenRecipeFound()
        {
            // Arrange
            var id = _fixture.Create<int>();
            var recipe = _fixture.Create<Recipe>();

            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetById(id)).Returns(recipe);

            // Act
            var actualResult = _systemUnderTest.GetById(id);

            // Assert
            actualResult.Should().Be(recipe);

            _multimediaServiceMock.Verify(
                multimediaService => multimediaService.AddPhotoLink(It.IsAny<IEnumerable<Recipe>>()),
                Times.Once);
        }

        [Fact]
        public void SearchRecipes_ShouldReturnEmptyCollection_WhenRecipesNotFound()
        {
            // Arrange
            var searchRecipesFilter = _fixture.Create<SearchRecipesFilter>();

            // Act
            var actualResult = _systemUnderTest.SearchRecipes(searchRecipesFilter);

            // Assert
            actualResult.Should().BeEmpty();
        }

        [Fact]
        public void SearchRecipes_ShouldAddPhotoLinks_WhenRecipesFound()
        {
            // Arrange
            var searchRecipesFilter = _fixture.Create<SearchRecipesFilter>();
            var recipes = _fixture.CreateMany<Recipe>();

            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.SearchRecipes(searchRecipesFilter)).Returns(recipes);

            // Act
            var actualResult = _systemUnderTest.SearchRecipes(searchRecipesFilter);

            // Assert
            actualResult.Should().HaveCount(recipes.Count());
            _multimediaServiceMock.Verify(multimediaService => multimediaService.AddPhotoLink(recipes), Times.Once);
        }

        [Fact]
        public async Task AddAsync_ShouldThrowValidationException_WhenInvalidRecipeDTOPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();
            var validationResult = _fixture.Create<ValidationResult>();

            _recipeDTOValidatorMock.Setup(validator => validator.Validate(recipeDTO)).Returns(validationResult);

            // Act
            var actual = () => _systemUnderTest.AddAsync(userId, recipeDTO);

            // Assert
            var exception = await actual.Should().ThrowExactlyAsync<ValidationException>();
            exception.Which.Errors.Should().BeSameAs(validationResult.Errors);
        }

        [Fact]
        public async Task AddAsync_ShouldUpdateRecipePhoto_WhenValidRecipeDTO()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            using var photo = _fixture
                .Build<MultimediaFile>()
                .With(multimediaFile => multimediaFile.Content, new MemoryStream())
                .Create();

            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();
            var validationResult = new ValidationResult();
            var recipe = _fixture.Create<Recipe>();
            var expectedPhotoFileName = _fixture.Create<string>();

            _recipeDTOValidatorMock.Setup(validator => validator.Validate(recipeDTO)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<Recipe>(recipeDTO)).Returns(recipe);
            _multimediaServiceMock.Setup(multimediaService => multimediaService.UpdateRecipePhotoAsync(null, photo)).ReturnsAsync(expectedPhotoFileName);

            // Act
            await _systemUnderTest.AddAsync(userId, recipeDTO);

            // Assert
            recipe.PhotoFileName.Should().Be(expectedPhotoFileName);

            _multimediaServiceMock.Verify(multimediaService =>
                multimediaService.UpdateRecipePhotoAsync(null, recipeDTO.Photo),
                Times.Once);
        }

        [Fact]
        public async Task AddAsync_ShouldAddNutrientsToIngredients_WhenValidRecipeDTOPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();
            var recipe = _fixture.Create<Recipe>();
            var validationResult = new ValidationResult();

            _recipeDTOValidatorMock
                .Setup(recipeDTOValidator => recipeDTOValidator.Validate(recipeDTO))
                .Returns(validationResult);

            _mapperMock.Setup(mapper => mapper.Map<Recipe>(recipeDTO)).Returns(recipe);

            // Act
            await _systemUnderTest.AddAsync(userId, recipeDTO);

            // Assert
            _nutrientsServiceMock.Verify(
                nutrientsService => nutrientsService.AddNutrientsToIngredientsAsync(recipe.RecipeIngredients),
                Times.Once);
        }

        [Fact]
        public async Task AddAsync_ShouldReturnAddedRecipeWithPhotoLink_WhenValidRecipeDTOPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var validationResult = new ValidationResult();
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();
            var recipe = _fixture.Create<Recipe>();

            _recipeDTOValidatorMock.Setup(validator => validator.Validate(recipeDTO)).Returns(validationResult);
            _mapperMock.Setup(mapper => mapper.Map<Recipe>(recipeDTO)).Returns(recipe);
            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.Add(recipe)).Returns(recipe);

            // Act
            var actualResult = await _systemUnderTest.AddAsync(userId, recipeDTO);

            // Assert
            actualResult.UserId.Should().Be(userId);

            _recipeRepositoryMock.Verify(recipeRepository => recipeRepository.Add(recipe), Times.Once);

            _unitOfWorkServiceMock.Verify(
                unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            _multimediaServiceMock.Verify(
                multimediaService => multimediaService.AddPhotoLink(It.IsAny<IEnumerable<Recipe>>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnNegativeId_WhenRecipeNotFound()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var expectedId = -1;

            // Act
            var actualResult = await _systemUnderTest.DeleteAsync(userId, recipeId);

            // Assert
            actualResult.Should().Be(expectedId);
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrowForbiddenException_WhenInvalidPermission()
        {
            // Arrange
            var userId = "21b24692-e614-44f3-9c95-8595e7aa486c";
            var recipeId = _fixture.Create<int>();
            var expectedErrorMessage = "User not allowed to delete the recipe.";
            var recipe = _fixture
                .Build<Recipe>()
                .With(recipe => recipe.UserId, "bbedeb2d-9e11-4bb5-965e-77a9bea61c55")
                .Create();

            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetById(recipeId)).Returns(recipe);

            // Act
            var actual = () => _systemUnderTest.DeleteAsync(userId, recipeId);

            // Assert
            await actual.Should().ThrowExactlyAsync<ForbiddenException>().WithMessage(expectedErrorMessage);
        }

        [Fact]
        public async Task DeleteAsync_ShouldUpdateRecipePhoto_WhenRecipeFoundAndValidPermission()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var photoFileName = _fixture.Create<string>();
            var recipe = _fixture
                .Build<Recipe>()
                .With(recipe => recipe.Id, recipeId)
                .With(recipe => recipe.UserId, userId)
                .With(recipe => recipe.PhotoFileName, photoFileName)
                .Create();

            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetById(recipeId)).Returns(recipe);
            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.Delete(recipe)).Returns(recipe);

            // Act
            await _systemUnderTest.DeleteAsync(userId, recipeId);

            // Assert
            _multimediaServiceMock.Verify(multimediaService =>
                multimediaService.UpdateRecipePhotoAsync(recipe.PhotoFileName, null),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnDeletedRecipeId_WhenValidPermission()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var recipe = _fixture
                .Build<Recipe>()
                .With(recipe => recipe.Id, recipeId)
                .With(recipe => recipe.UserId, userId)
                .Create();

            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetById(recipeId)).Returns(recipe);
            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.Delete(recipe)).Returns(recipe);

            // Act
            var actualResult = await _systemUnderTest.DeleteAsync(userId, recipeId);

            // Assert
            actualResult.Should().Be(recipeId);

            _recipeRepositoryMock.Verify(recipeRepository => recipeRepository.Delete(recipe), Times.Once);

            _unitOfWorkServiceMock.Verify(
                unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowValidationException_WhenInvalidRecipeDTOPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();
            var validationResult = _fixture.Create<ValidationResult>();

            _recipeDTOValidatorMock.Setup(validator => validator.Validate(recipeDTO)).Returns(validationResult);

            // Act
            var actual = () => _systemUnderTest.UpdateAsync(userId, recipeId, recipeDTO);

            // Assert
            var exception = await actual.Should().ThrowExactlyAsync<ValidationException>();
            exception.Which.Errors.Should().BeSameAs(validationResult.Errors);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnNull_WhenRecipeNotFound()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var validationResult = new ValidationResult();
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();

            _recipeDTOValidatorMock.Setup(validator => validator.Validate(recipeDTO)).Returns(validationResult);

            // Act
            var actualResult = await _systemUnderTest.UpdateAsync(userId, recipeId, recipeDTO);

            // Assert
            actualResult.Should().BeNull();
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrowForbiddenException_WhenInvalidPermission()
        {
            // Arrange
            var userId = "fed5b6e4-96b7-423c-8000-aefc8489a961";
            var recipeId = _fixture.Create<int>();
            var validationResult = new ValidationResult();
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();
            var expectedErrorMessage = "User not allowed to update the recipe.";
            var recipe = _fixture
                .Build<Recipe>()
                .With(recipe => recipe.UserId, "c4684049-6392-45b6-9037-0379f8b20b42")
                .Create();

            _recipeDTOValidatorMock.Setup(validator => validator.Validate(recipeDTO)).Returns(validationResult);
            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetById(recipeId)).Returns(recipe);

            // Act
            var actual = () => _systemUnderTest.UpdateAsync(userId, recipeId, recipeDTO);

            // Assert
            await actual.Should().ThrowExactlyAsync<ForbiddenException>().WithMessage(expectedErrorMessage);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateRecipePhoto_WhenRecipeFoundAndValidPermission()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var validationResult = new ValidationResult();
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();
            var previousName = _fixture.Create<string>();
            var expectedPhotoFileName = _fixture.Create<string>();
            var recipe = _fixture
                .Build<Recipe>()
                .With(recipe => recipe.UserId, userId)
                .With(recipe => recipe.PhotoFileName, previousName)
                .Create();

            _recipeDTOValidatorMock.Setup(validator => validator.Validate(recipeDTO)).Returns(validationResult);
            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetById(recipeId)).Returns(recipe);
            _mapperMock.Setup(mapper => mapper.Map(recipeDTO, recipe)).Returns(recipe);

            _multimediaServiceMock.Setup(multimediaService => multimediaService
                .UpdateRecipePhotoAsync(previousName, recipeDTO.Photo))
                .ReturnsAsync(expectedPhotoFileName);

            // Act
            await _systemUnderTest.UpdateAsync(userId, recipeId, recipeDTO);

            // Assert
            recipe.PhotoFileName.Should().Be(expectedPhotoFileName);

            _multimediaServiceMock.Verify(multimediaService =>
                multimediaService.UpdateRecipePhotoAsync(previousName, recipeDTO.Photo),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldAddNutrientsToIngredients_WhenValidRecipeDTOPassedAndUserHasPermission()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();
            var recipe = _fixture.Build<Recipe>().With(recipe => recipe.UserId, userId).Create();
            var validationResult = new ValidationResult();

            _recipeDTOValidatorMock
                .Setup(recipeDTOValidator => recipeDTOValidator.Validate(recipeDTO))
                .Returns(validationResult);

            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetById(recipeId)).Returns(recipe);
            _mapperMock.Setup(mapper => mapper.Map(recipeDTO, recipe)).Returns(recipe);

            // Act
            await _systemUnderTest.UpdateAsync(userId, recipeId, recipeDTO);

            // Assert
            _nutrientsServiceMock.Verify(nutrientsService =>
                nutrientsService.AddNutrientsToIngredientsAsync(recipe.RecipeIngredients),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnUpdatedRecipeWithPhotoLink_WhenValidRecipeDTOPassedAndUserHasPermission()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var recipeId = _fixture.Create<int>();
            var validationResult = new ValidationResult();
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();
            var recipe = _fixture.Build<Recipe>().With(recipe => recipe.UserId, userId).Create();

            _recipeDTOValidatorMock.Setup(validator => validator.Validate(recipeDTO)).Returns(validationResult);
            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetById(recipeId)).Returns(recipe);
            _mapperMock.Setup(mapper => mapper.Map(recipeDTO, recipe)).Returns(recipe);
            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.Update(recipe)).Returns(recipe);

            // Act
            var actualResult = await _systemUnderTest.UpdateAsync(userId, recipeId, recipeDTO);

            // Assert
            actualResult.Should().Be(recipe);

            _recipeRepositoryMock.Verify(recipeRepository => recipeRepository.Update(recipe), Times.Once);

            _unitOfWorkServiceMock.Verify(
                unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            _multimediaServiceMock.Verify(multimediaService =>
                multimediaService.AddPhotoLink(It.IsAny<IEnumerable<Recipe>>()),
                Times.Once);
        }
    }
}
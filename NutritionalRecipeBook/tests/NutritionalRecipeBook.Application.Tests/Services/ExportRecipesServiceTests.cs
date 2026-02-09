using AutoFixture;
using Moq;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class ExportRecipesServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<IRecipeRepository> _recipeRepositoryMock;
        private readonly Mock<IEncoding> _encodingMock;
        private readonly Mock<IRecipeConverter> _recipeConverterMock;
        private readonly ExportRecipesService _systemUnderTest;

        public ExportRecipesServiceTests()
        {
            _fixture = new Fixture();
            _recipeRepositoryMock = new Mock<IRecipeRepository>();
            _encodingMock = new Mock<IEncoding>();
            _recipeConverterMock = new Mock<IRecipeConverter>();

            _systemUnderTest = new ExportRecipesService(
                _recipeRepositoryMock.Object,
                _encodingMock.Object,
                _recipeConverterMock.Object);
        }

        [Fact]
        public void Export_ShouldConvertSerializedRecipesToBytes_WhenRecipeIdsPassed()
        {
            // Arrange
            var ids = _fixture.CreateMany<int>();
            var recipes = _fixture.CreateMany<Recipe>();
            var serializedRecipes = _fixture.Create<string>();

            _recipeRepositoryMock.Setup(recipeRepository => recipeRepository.GetByIds(ids)).Returns(recipes);
            _recipeConverterMock.Setup(recipeSerializer => recipeSerializer.Serialize(recipes)).Returns(serializedRecipes);

            // Act
            _systemUnderTest.Export(ids);

            // Assert
            _recipeRepositoryMock.Verify(recipeRepository => recipeRepository.GetByIds(ids), Times.Once);
            _recipeConverterMock.Verify(recipeSerializer => recipeSerializer.Serialize(recipes), Times.Once);
            _encodingMock.Verify(encoding => encoding.GetBytes(serializedRecipes), Times.Once);
        }
    }
}
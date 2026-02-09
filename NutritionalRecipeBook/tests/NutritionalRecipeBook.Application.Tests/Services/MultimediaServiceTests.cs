using Microsoft.Extensions.Options;
using AutoFixture;
using Moq;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Application.Utils;
using NutritionalRecipeBook.Domain.Entities;
using FluentAssertions;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class MultimediaServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<IGuid> _guidMock;
        private readonly ImageStorageOptions _imageStorageOptions;
        private readonly MultimediaService _systemUnderTest;

        public MultimediaServiceTests()
        {
            _fixture = new Fixture();
            _guidMock = new Mock<IGuid>();
            _imageStorageOptions = _fixture.Create<ImageStorageOptions>();

            var optionsMock = new Mock<IOptions<ImageStorageOptions>>();
            optionsMock.Setup(options => options.Value).Returns(_imageStorageOptions);

            _systemUnderTest = new MultimediaService(_guidMock.Object, optionsMock.Object);
        }

        [Fact]
        public void AddPhotoLink_ShouldAddPhotoLinks_WhenPhotoFileNameNotNull()
        {
            // Arrange
            var recipes = _fixture.CreateMany<Recipe>(1).ToList();
            var expectedPhotoFileName = $"{_imageStorageOptions.Url}/{recipes[0].PhotoFileName}.jpg";

            // Act
            _systemUnderTest.AddPhotoLink(recipes);

            // Assert
            recipes.First().PhotoFileName.Should().Be(expectedPhotoFileName);
        }

        [Fact]
        public void AddPhotoLink_ShouldNotAddPhotoLinks_WhenNullPhotoFileName()
        {
            // Arrange
            var recipes = _fixture.Build<Recipe>().With(recipe => recipe.PhotoFileName, (string)null).CreateMany(1);

            // Act
            _systemUnderTest.AddPhotoLink(recipes);

            // Assert
            recipes.First().PhotoFileName.Should().BeNull();
        }

        [Fact]
        public void GenerateFileName_ShouldGenerateFileName_WhenNotNullNamePassed()
        {
            // Arrange
            var name = _fixture.Create<string>();
            var fileGuid = _fixture.Create<Guid>();

            _guidMock.Setup(guid => guid.NewGuid()).Returns(fileGuid);

            // Act
            var actualResult = _systemUnderTest.GenerateFileName(name);

            // Assert
            actualResult.Should().Be(fileGuid.ToString());
        }

        [Fact]
        public void GenerateFileName_ShouldNotGenerateFileName_WhenNullNamePassed()
        {
            // Arrange
            var name = (string)null;

            // Act
            var actualResult = _systemUnderTest.GenerateFileName(name);

            // Assert
            actualResult.Should().BeNull();
        }

        [Fact]
        public void GetFileName_ShouldGenerateNewFileName_WhenNameChanged()
        {
            // Arrange
            var previousFileName = _fixture.Create<string>();
            var previousName = "fakePreviousName";
            var newName = "fakeNewName";

            // Act
            _systemUnderTest.GetFileName(previousFileName, previousName, newName);

            // Assert
            _guidMock.Verify(guid => guid.NewGuid(), Times.Once);
        }

        [Fact]
        public void GetFileName_ShouldNotGenerateNewFileName_WhenNameNotChanged()
        {
            // Arrange
            var previousFileName = _fixture.Create<string>();
            var previousName = "fakeName";
            var newName = previousName;

            // Act
            _systemUnderTest.GetFileName(previousFileName, previousName, newName);

            // Assert
            _guidMock.Verify(guid => guid.NewGuid(), Times.Never);
        }
    }
}
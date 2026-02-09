using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AutoFixture;
using FluentAssertions;
using Moq;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;
using NutritionalRecipeBook.Infrastructure.Interfaces;
using NutritionalRecipeBook.Infrastructure.Utils;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class MultimediaServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<IUpdatePhotoFunctionService> _updatePhotoFunctionServiceMock;
        private readonly Mock<ILogger<MultimediaService>> _loggerMock;
        private readonly BlobStorageOptions _blobStorageOptions;
        private readonly MultimediaService _systemUnderTest;

        public MultimediaServiceTests()
        {
            _fixture = new Fixture();
            _updatePhotoFunctionServiceMock = new Mock<IUpdatePhotoFunctionService>();
            _loggerMock = new Mock<ILogger<MultimediaService>>();
            _blobStorageOptions = _fixture.Create<BlobStorageOptions>();

            var optionsMock = new Mock<IOptions<BlobStorageOptions>>();
            optionsMock.Setup(options => options.Value).Returns(_blobStorageOptions);

            _systemUnderTest = new MultimediaService(
                _updatePhotoFunctionServiceMock.Object,
                optionsMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public void AddPhotoLink_ShouldAddPhotoLinks_WhenPhotoFileNameNotNull()
        {
            // Arrange
            var recipes = _fixture.CreateMany<Recipe>(1).ToList();
            var expectedPhotoFileName = $"{_blobStorageOptions.Uri}/{_blobStorageOptions.PhotosContainer}/{recipes[0].PhotoFileName}";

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
        public async Task UpdateRecipePhotoAsync_ShouldReturnNull_WhenNullPhotoAndPreviousName()
        {
            // Arrange
            var previousName = (string)null;
            var photo = (MultimediaFile)null;

            // Act
            var actualResult = await _systemUnderTest.UpdateRecipePhotoAsync(previousName, photo);

            // Assert
            actualResult.Should().BeNull();

            _updatePhotoFunctionServiceMock.Verify(updatePhotoFunctionService =>
                updatePhotoFunctionService.UpdateAsync(It.IsAny<string>(), It.IsAny<MultimediaFile>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateRecipePhotoAsync_ShouldReturnPreviousName_WhenPhotoFullNameEqualsPreviousName()
        {
            // Arrange
            using var photo = _fixture.Build<MultimediaFile>().With(photo => photo.Content, new MemoryStream()).Create();
            var previousName = $"{photo.Name}{photo.Extension}";

            // Act
            var actualResult = await _systemUnderTest.UpdateRecipePhotoAsync(previousName, photo);

            // Assert
            actualResult.Should().Be(previousName);

            _updatePhotoFunctionServiceMock.Verify(updatePhotoFunctionService =>
                updatePhotoFunctionService.UpdateAsync(It.IsAny<string>(), It.IsAny<MultimediaFile>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateRecipePhotoAsync_ShouldUpdateRecipePhoto_WhenPhotoFullNameNotEqualsPreviousName()
        {
            // Arrange
            using var photo = _fixture.Build<MultimediaFile>().With(photo => photo.Content, new MemoryStream()).Create();
            var previousName = "fakePreviousName";
            var expectedPhotoFileName = _fixture.Create<string>();

            _updatePhotoFunctionServiceMock
                .Setup(updatePhotoFunctionService => updatePhotoFunctionService.UpdateAsync(previousName, photo))
                .ReturnsAsync(expectedPhotoFileName);

            // Act
            var actualResult = await _systemUnderTest.UpdateRecipePhotoAsync(previousName, photo);

            // Assert
            actualResult.Should().Be(expectedPhotoFileName);

            _updatePhotoFunctionServiceMock.Verify(updatePhotoFunctionService =>
                updatePhotoFunctionService.UpdateAsync(previousName, photo),
                Times.Once);
        }

        [Fact]
        public async Task UpdateRecipePhotoAsync_ShouldReturnNull_WhenExceptionThrown()
        {
            // Arrange
            using var photo = _fixture.Build<MultimediaFile>().With(photo => photo.Content, new MemoryStream()).Create();
            var previousName = "fakePreviousName";
            var exception = _fixture.Create<Exception>();

            _updatePhotoFunctionServiceMock
                .Setup(updatePhotoFunctionService => updatePhotoFunctionService.UpdateAsync(previousName, photo))
                .ThrowsAsync(exception);

            // Act
            var actualResult = await _systemUnderTest.UpdateRecipePhotoAsync(previousName, photo);

            // Assert
            actualResult.Should().BeNull();
        }
    }
}
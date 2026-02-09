using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Application.Tests.Mapping
{
    [Collection(MapperConfigurationCollection.Name)]
    public class RecipeDTOMappingProfileTests
    {
        private readonly IFixture _fixture;
        private readonly Mapper _systemUnderTest;

        public RecipeDTOMappingProfileTests(MapperConfigurationFixture mapperConfigurationFixture)
        {
            _fixture = new Fixture();
            _systemUnderTest = new Mapper(mapperConfigurationFixture.Configuration);
        }

        [Fact]
        public void Map_ShouldReturnExpectedRecipe_WhenRecipeDTOPassed()
        {
            // Arrange
            using var photo = _fixture.Build<MultimediaFile>().With(multimediaFile => multimediaFile.Content, new MemoryStream()).Create();
            var recipeDTO = _fixture.Build<RecipeDTO>().With(recipeDTO => recipeDTO.Photo, photo).Create();

            // Act
            var actualResult = _systemUnderTest.Map<Recipe>(recipeDTO);

            // Assert
            actualResult.Should().BeEquivalentTo(recipeDTO, options => options.ExcludingMissingMembers());
        }
    }
}
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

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
            var recipeDTO = _fixture.Create<RecipeDTO>();

            // Act
            var actualResult = _systemUnderTest.Map<Recipe>(recipeDTO);

            // Assert
            actualResult.Should().BeEquivalentTo(recipeDTO, options => options.ExcludingMissingMembers());
        }
    }
}
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.DTOs;

namespace NutritionalRecipeBook.Application.Tests.Mapping
{
    [Collection(MapperConfigurationCollection.Name)]
    public class FoodNutrientsMappingProfileTests
    {
        private readonly IFixture _fixture;
        private readonly Mapper _systemUnderTest;

        public FoodNutrientsMappingProfileTests(MapperConfigurationFixture mapperConfigurationFixture)
        {
            _fixture = new Fixture();
            _systemUnderTest = new Mapper(mapperConfigurationFixture.Configuration);
        }

        [Fact]
        public void Map_ShouldReturnExpectedRecipeIngredient_WhenFoodNutrientsPassed()
        {
            // Arrange
            var foodNutrients = _fixture.Create<FoodNutrients>();

            // Act
            var actualResult = _systemUnderTest.Map<RecipeIngredient>(foodNutrients);

            // Assert
            actualResult.Should().BeEquivalentTo(foodNutrients, options => options.ExcludingMissingMembers());
        }
    }
}
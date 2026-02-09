using AutoFixture;
using AutoMapper;
using FluentAssertions;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Tests.Mapping
{
    [Collection(MapperConfigurationCollection.Name)]
    public class ShoppingListIngredientDTOMappingProfileTests
    {
        private readonly IFixture _fixture;
        private readonly Mapper _systemUnderTest;

        public ShoppingListIngredientDTOMappingProfileTests(MapperConfigurationFixture mapperConfigurationFixture)
        {
            _fixture = new Fixture();
            _systemUnderTest = new Mapper(mapperConfigurationFixture.Configuration);
        }

        [Fact]
        public void Map_ShouldReturnExpectedShoppingListIngredient_WhenShoppingListIngredientDTO()
        {
            // Arrange
            var shoppingListIngredientDTO = _fixture.Create<ShoppingListIngredientDTO>();

            // Act
            var actualResult = _systemUnderTest.Map<ShoppingListIngredient>(shoppingListIngredientDTO);

            // Assert
            actualResult.Should().BeEquivalentTo(shoppingListIngredientDTO, options => options.ExcludingMissingMembers());
        }
    }
}
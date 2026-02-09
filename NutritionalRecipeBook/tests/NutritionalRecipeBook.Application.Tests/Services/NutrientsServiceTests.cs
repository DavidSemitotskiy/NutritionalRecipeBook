using Microsoft.Extensions.Logging;
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using Moq;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Enums;
using NutritionalRecipeBook.Infrastructure.DTOs;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class NutrientsServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<INutritionixApiService> _nutritionixApiServiceMock;
        private readonly Mock<ILogger<NutrientsService>> _loggerMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly NutrientsService _systemUnderTest;

        public NutrientsServiceTests()
        {
            _fixture = new Fixture();
            _nutritionixApiServiceMock = new Mock<INutritionixApiService>();
            _loggerMock = new Mock<ILogger<NutrientsService>>();
            _mapperMock = new Mock<IMapper>();

            _systemUnderTest = new NutrientsService(
                _nutritionixApiServiceMock.Object,
                _loggerMock.Object,
                _mapperMock.Object);
        }

        [Fact]
        public async Task AddNutrientsToIngredientsAsync_ShouldCatchException_WhenExceptionThrown()
        {
            // Arrange
            var ingredients = _fixture.CreateMany<RecipeIngredient>();
            var exception = _fixture.Create<Exception>();

            _nutritionixApiServiceMock
                .Setup(nutritionixApiService => nutritionixApiService.GetNutrientsAsync(ingredients))
                .ThrowsAsync(exception);

            // Act
            var actual = () => _systemUnderTest.AddNutrientsToIngredientsAsync(ingredients);

            // Assert
            await actual.Should().NotThrowAsync();
        }

        [Fact]
        public async Task AddNutrientsToIngredientsAsync_ShouldAddNutrientsAsExpected_WhenNutrientsReturned()
        {
            // Arrange
            var ingredients = new List<RecipeIngredient>
            {
                new RecipeIngredient
                {
                    IngredientName = "fakeIngredient1",
                    Measurement = Measurement.G,
                    Quantity = 3
                },
                new RecipeIngredient
                {
                    IngredientName = "fakeIngredient2",
                    Measurement = Measurement.Slice,
                    Quantity = 4
                },
                new RecipeIngredient
                {
                    IngredientName = "fakeIngredient1",
                    Measurement = Measurement.G,
                    Quantity = 3
                }
            };

            var nutrientsResult = new NutrientsResult
            {
                Foods = new List<FoodNutrients>
                {
                    _fixture
                        .Build<FoodNutrients>()
                        .With(foodNutrients => foodNutrients.FoodName, ingredients[0].IngredientName)
                        .With(foodNutrients => foodNutrients.ServingUnit, ingredients[0].Measurement.ToString())
                        .With(foodNutrients => foodNutrients.ServingQuantity, ingredients[0].Quantity)
                        .Create(),
                    _fixture
                        .Build<FoodNutrients>()
                        .With(foodNutrients => foodNutrients.FoodName, ingredients[2].IngredientName)
                        .With(foodNutrients => foodNutrients.ServingUnit, ingredients[2].Measurement.ToString().ToLower())
                        .With(foodNutrients => foodNutrients.ServingQuantity, ingredients[2].Quantity)
                        .Create(),
                    _fixture
                        .Build<FoodNutrients>()
                        .With(foodNutrients => foodNutrients.FoodName, ingredients[1].IngredientName.ToUpper())
                        .With(foodNutrients => foodNutrients.ServingUnit, ingredients[1].Measurement.ToString())
                        .With(foodNutrients => foodNutrients.ServingQuantity, ingredients[1].Quantity)
                        .Create(),
                }
            };

            _nutritionixApiServiceMock
                .Setup(nutritionixApiService => nutritionixApiService.GetNutrientsAsync(ingredients))
                .ReturnsAsync(nutrientsResult);

            // Act
            await _systemUnderTest.AddNutrientsToIngredientsAsync(ingredients);

            // Assert
            _mapperMock.Verify(mapper => mapper.Map(nutrientsResult.Foods.ElementAt(0), ingredients[0]), Times.Once);
            _mapperMock.Verify(mapper => mapper.Map(nutrientsResult.Foods.ElementAt(1), ingredients[2]), Times.Once);
            _mapperMock.Verify(mapper => mapper.Map(nutrientsResult.Foods.ElementAt(2), ingredients[1]), Times.Once);
        }
    }
}
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using Moq;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Domain.Enums;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Tests.Services
{
    public class ShoppingListServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<IShoppingListRepository> _shoppingListRepositoryMock;
        private readonly Mock<IUnitOfWorkService> _unitOfWorkServiceMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly ShoppingListService _systemUnderTest;

        public ShoppingListServiceTests()
        {
            _fixture = new Fixture();
            _shoppingListRepositoryMock = new Mock<IShoppingListRepository>();
            _unitOfWorkServiceMock = new Mock<IUnitOfWorkService>();
            _mapperMock = new Mock<IMapper>();

            _systemUnderTest = new ShoppingListService(
                _shoppingListRepositoryMock.Object,
                _unitOfWorkServiceMock.Object,
                _mapperMock.Object);
        }

        [Fact]
        public void GetByUserId_ShouldReturnNull_WhenShoppingListNotFoundByUserId()
        {
            // Arrange
            var userId = _fixture.Create<string>();

            // Act
            var actualResult = _systemUnderTest.GetByUserId(userId);

            // Assert
            actualResult.Should().BeNull();
        }

        [Fact]
        public void GetByUserId_ShouldReturnShoppingList_WhenShoppingListFoundByUserId()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var shoppingList = _fixture.Create<ShoppingList>();

            _shoppingListRepositoryMock.Setup(shoppingListRepository => shoppingListRepository.GetByUserId(userId)).Returns(shoppingList);

            // Act
            var actualResult = _systemUnderTest.GetByUserId(userId);

            // Assert
            actualResult.Should().Be(shoppingList);
        }

        [Fact]
        public async Task AddIngredientsAsync_ShouldCreateShoppingList_WhenShoppingListNotFoundByUserId()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var ingredients = _fixture.CreateMany<ShoppingListIngredientDTO>();

            // Act
            await _systemUnderTest.AddIngredientsAsync(userId, ingredients);

            // Assert
            _shoppingListRepositoryMock.Verify(
                shoppingListRepository => shoppingListRepository.Add(It.Is<ShoppingList>(shoppingList =>
                    shoppingList.UserId == userId)),
                Times.Once);

            _shoppingListRepositoryMock.Verify(shoppingListRepository => shoppingListRepository.Update(It.IsAny<ShoppingList>()), Times.Never);
            _unitOfWorkServiceMock.Verify(unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task AddIngredientsAsync_ShouldUpdateShoppingList_WhenShoppingListFoundByUserId()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var ingredients = _fixture.CreateMany<ShoppingListIngredientDTO>();
            var shoppingList = _fixture.Create<ShoppingList>();

            _shoppingListRepositoryMock.Setup(shoppingListRepository => shoppingListRepository.GetByUserId(userId)).Returns(shoppingList);

            // Act
            await _systemUnderTest.AddIngredientsAsync(userId, ingredients);

            // Assert
            _shoppingListRepositoryMock.Verify(shoppingListRepository => shoppingListRepository.Add(It.IsAny<ShoppingList>()), Times.Never);
            _shoppingListRepositoryMock.Verify(shoppingListRepository => shoppingListRepository.Update(shoppingList), Times.Once);
            _unitOfWorkServiceMock.Verify(unitOfWorkService => unitOfWorkService.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task AddIngredientsAsync_ShouldAggregateIngredients_WhenShoppingListIngredientsPassed()
        {
            // Arrange
            var userId = _fixture.Create<string>();
            var ingredientDTOs = _fixture.CreateMany<ShoppingListIngredientDTO>();

            var shoppingList = new ShoppingList
            {
                UserId = userId,
                ShoppingListIngredients = new List<ShoppingListIngredient>
                {
                    new ShoppingListIngredient
                    {
                        IngredientName = "fakeingredient2",
                        Quantity = 4,
                        Measurement = Measurement.Slice
                    }
                }
            };

            var ingredientsToAdd = new List<ShoppingListIngredient>
            {
                new ShoppingListIngredient
                {
                    IngredientName = "FakeIngredient1",
                    Quantity = 3,
                    Measurement = Measurement.Cup
                },
                new ShoppingListIngredient
                {
                    IngredientName = "fakeingredient1",
                    Quantity = 1,
                    Measurement = Measurement.Cup
                },
                new ShoppingListIngredient
                {
                    IngredientName = "fakeingredient2",
                    Quantity = 5,
                    Measurement = Measurement.Slice
                },
                new ShoppingListIngredient
                {
                    IngredientName = "fakeIngredient2",
                    Quantity = 2,
                    Measurement = Measurement.Cup
                    }
            };

            var expectedAggregatedIngredients = new List<ShoppingListIngredient>
            {
                new ShoppingListIngredient
                {
                    IngredientName = "fakeingredient2",
                    Quantity = 9,
                    Measurement = Measurement.Slice
                },
                new ShoppingListIngredient
                {
                    IngredientName = "FakeIngredient1",
                    Quantity = 4,
                    Measurement = Measurement.Cup
                },
                new ShoppingListIngredient
                {
                    IngredientName = "fakeIngredient2",
                    Quantity = 2,
                    Measurement = Measurement.Cup
                }
            };

            _shoppingListRepositoryMock.Setup(shoppingListRepository => shoppingListRepository.GetByUserId(userId)).Returns(shoppingList);
            _shoppingListRepositoryMock.Setup(shoppingListRepository => shoppingListRepository.Update(shoppingList)).Returns(shoppingList);

            _mapperMock
                .Setup(mapper => mapper.Map<IEnumerable<ShoppingListIngredient>>(ingredientDTOs))
                .Returns(ingredientsToAdd);

            // Act
            var actualResult = await _systemUnderTest.AddIngredientsAsync(userId, ingredientDTOs);

            // Assert
            actualResult.ShoppingListIngredients.Should().BeEquivalentTo(expectedAggregatedIngredients);
        }
    }
}
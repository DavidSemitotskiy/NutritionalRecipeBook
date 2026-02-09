using System.Text;
using AutoFixture;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using Moq;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Application.Validators;
using NutritionalRecipeBook.Application.Wrappers;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Tests.IntegrationTests
{
    [Trait("Category", "IntegrationTests")]
    public class ImportRecipesServiceTests
    {
        private readonly IFixture _fixture;
        private readonly Mock<IRecipeRepository> _recipeRepositoryMock;
        private readonly RecipeConverterWrapper _recipeConverter;
        private readonly Mock<IUnitOfWorkService> _unitOfWorkServiceMock;
        private readonly Mock<INutrientsService> _nutrientsServiceMock;
        private readonly RecipeDTOsValidator _recipeDTOsValidator;
        private readonly Mock<IMapper> _mapperMock;
        private readonly ImportRecipesService _systemUnderTest;

        public ImportRecipesServiceTests()
        {
            _fixture = new Fixture();
            _recipeRepositoryMock = new Mock<IRecipeRepository>();
            _recipeConverter = new RecipeConverterWrapper();
            _unitOfWorkServiceMock = new Mock<IUnitOfWorkService>();
            _nutrientsServiceMock = new Mock<INutrientsService>();
            _recipeDTOsValidator = new RecipeDTOsValidator();
            _mapperMock = new Mock<IMapper>();

            _systemUnderTest = new ImportRecipesService(
                _recipeRepositoryMock.Object,
                _recipeConverter,
                _unitOfWorkServiceMock.Object,
                _nutrientsServiceMock.Object,
                _recipeDTOsValidator,
                _mapperMock.Object);
        }

        [Theory]
        [MemberData(nameof(GetValidRecipeDTOsJson))]
        public async Task ImportAsync_ShouldNotThrowValidationException_WhenValidJsonFileAndRecipeDTOs(string recipeDTOsJson)
        {
            // Arrange
            var userId = _fixture.Create<string>();
            using var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(recipeDTOsJson));

            // Act
            var actual = () => _systemUnderTest.ImportAsync(userId, memoryStream);

            // Assert
            await actual.Should().NotThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task ImportAsync_ShouldThrowValidationException_WhenEmptyJsonFilePassed()
        {
            // Arrange
            var expectedErrorMessage = "Recipes import failed due to invalid JSON format.";
            var userId = _fixture.Create<string>();
            var emptyJson = "";
            using var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(emptyJson));

            // Act
            var actual = () => _systemUnderTest.ImportAsync(userId, memoryStream);

            // Assert
            await actual.Should().ThrowExactlyAsync<ValidationException>().WithMessage(expectedErrorMessage);
        }

        [Fact]
        public async Task ImportAsync_ShouldThrowValidationException_WhenJsonFileWithRepeatedKeysPassed()
        {
            // Arrange
            var expectedErrorMessage = "Recipes import failed due to invalid JSON format.";
            var userId = _fixture.Create<string>();
            var jsonWithRepeatedKeys = @"
                [
                    {
                        ""recipeName"": ""fakeRecipeName"",
                        ""recipeName"": ""fakeRecipeName2"",
                        ""description"": ""fakeDescription"",
                        ""cookingSteps"": null,
                        ""recipeIngredients"": null
                    }
                ]
            ";

            using var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonWithRepeatedKeys));

            // Act
            var actual = () => _systemUnderTest.ImportAsync(userId, memoryStream);

            // Assert
            await actual.Should().ThrowExactlyAsync<ValidationException>().WithMessage(expectedErrorMessage);
        }

        [Theory]
        [MemberData(nameof(GetInvalidRecipeDTOsJson))]
        public async Task ImportAsync_ShouldThrowValidationException_WhenInvalidRecipeDTOsPassedInJsonFile(string invalidRecipeDTOsJson)
        {
            // Arrange
            var userId = _fixture.Create<string>();
            using var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(invalidRecipeDTOsJson));

            // Act
            var actual = () => _systemUnderTest.ImportAsync(userId, memoryStream);

            // Assert
            await actual.Should().ThrowExactlyAsync<ValidationException>();
        }

        public static IEnumerable<object[]> GetValidRecipeDTOsJson()
        {
            yield return new object[]
            {
                @"
                    [
                        {
                            ""recipeName"": ""fakeRecipeName1"",
                            ""description"": ""fakeDescription"",
                            ""cookingSteps"": [
                                {
                                    ""stepOrder"": 1,
                                    ""instruction"": ""fakeInstruction1""
                                },
                                {
                                    ""stepOrder"": 2,
                                    ""instruction"": ""fakeInstruction2""
                                }
                            ],
                            ""recipeIngredients"": [
                                {
                                    ""ingredientName"": ""fakeIngredientName1"",
                                    ""quantity"": 23,
                                    ""measurement"": 1
                                },
                                {
                                    ""ingredientName"": ""fakeIngredientName2"",
                                    ""quantity"": 47,
                                    ""measurement"": 0
                                }
                            ]
                        },
                        {
                            ""recipeName"": ""fakeRecipeName2"",
                            ""description"": null,
                            ""cookingSteps"": null,
                            ""recipeIngredients"": null
                        }
                    ]
                "
            };

            yield return new object[]
            {
                @"
                    [
                        {
                            ""recipeName"": ""fakeRecipeName"",
                            ""description"": null,
                            ""cookingSteps"": [
                                {
                                    ""stepOrder"": 3,
                                    ""instruction"": ""fakeInstruction1""
                                },
                                {
                                    ""stepOrder"": 4,
                                    ""instruction"": ""fakeInstruction2""
                                }
                            ],
                            ""recipeIngredients"": [
                                {
                                    ""ingredientName"": ""fakeIngredientName1"",
                                    ""quantity"": 45,
                                    ""measurement"": 0
                                },
                                {
                                    ""ingredientName"": ""fakeIngredientName2"",
                                    ""quantity"": 5,
                                    ""measurement"": 1
                                }
                            ]
                        }
                    ]
                "
            };
        }

        public static IEnumerable<object[]> GetInvalidRecipeDTOsJson()
        {
            yield return new object[]
            {
                "[]"
            };

            yield return new object[]
            {
                @"
                    [
                        {
                            ""recipeName"": """",
                            ""description"": null,
                            ""cookingSteps"": null,
                            ""recipeIngredients"": null
                        }
                    ]
                "
            };

            yield return new object[]
            {
                @"
                    [
                        {
                            ""recipeName"": ""fakeRecipeName"",
                            ""description"": null,
                            ""cookingSteps"": null,
                            ""recipeIngredients"": null
                        },
                        {
                            ""description"": null,
                            ""cookingSteps"": null,
                            ""recipeIngredients"": null
                        }
                    ]
                "
            };

            yield return new object[]
            {
                @"
                    [
                        {
                            ""recipeName"": ""fakeRecipeNameeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee"",
                            ""description"": null,
                            ""cookingSteps"": [
                                {
                                    ""stepOrder"": -23,
                                    ""instruction"": """"
                                },
                                {
                                    ""stepOrder"": 4,
                                    ""instruction"": ""fakeInstruction2""
                                }
                            ],
                            ""recipeIngredients"": [
                                {
                                    ""quantity"": 45,
                                    ""measurement"": 44
                                },
                                {
                                    ""ingredientName"": ""fakeIngredientName2"",
                                    ""quantity"": -5,
                                    ""measurement"": 1
                                }
                            ]
                        }
                    ]
                "
            };

            yield return new object[]
            {
                @"
                    [
                        {
                            ""recipeName"": ""fakeRecipeName"",
                            ""description"": null,
                            ""cookingSteps"": [],
                            ""recipeIngredients"": []
                        }
                    ]
                "
            };
        }
    }
}
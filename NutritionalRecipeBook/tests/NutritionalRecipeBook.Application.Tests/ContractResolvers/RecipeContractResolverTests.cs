using FluentAssertions;
using Newtonsoft.Json.Serialization;
using NutritionalRecipeBook.Application.ContractResolvers;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.Tests.ContractResolvers
{
    public class RecipeContractResolverTests
    {
        private readonly RecipeContractResolver _systemUnderTests;

        public RecipeContractResolverTests()
        {
            _systemUnderTests = new RecipeContractResolver();
        }

        [Theory]
        [MemberData(nameof(GetIncludedPropertiesByType))]
        public void ResolveContract_ShouldContainExpectedProperties_WhenTypePassed(Type type, List<string> expectedProperties)
        {
            // Arrange
            // Act
            var actualResult = _systemUnderTests.ResolveContract(type) as JsonObjectContract;

            // Assert
            actualResult.Properties.Count.Should().Be(expectedProperties.Count);
            actualResult.Properties.Select(jsonProperty => jsonProperty.UnderlyingName).Should().Contain(expectedProperties);
        }

        public static IEnumerable<object[]> GetIncludedPropertiesByType()
        {
            yield return new object[]
            {
                typeof(Recipe),
                new List<string>
                {
                    nameof(Recipe.CookingSteps),
                    nameof(Recipe.RecipeIngredients),
                    nameof(Recipe.RecipeName),
                    nameof(Recipe.Description)
                }
            };

            yield return new object[]
            {
                typeof(RecipeIngredient),
                new List<string>
                {
                    nameof(RecipeIngredient.IngredientName),
                    nameof(RecipeIngredient.Measurement),
                    nameof(RecipeIngredient.Quantity)
                }
            };

            yield return new object[]
            {
                typeof(CookingStep),
                new List<string>
                {
                    nameof(CookingStep.StepOrder),
                    nameof(CookingStep.Instruction)
                }
            };
        }
    }
}
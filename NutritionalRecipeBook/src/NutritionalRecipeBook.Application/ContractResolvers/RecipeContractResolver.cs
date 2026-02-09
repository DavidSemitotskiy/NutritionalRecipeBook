using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NutritionalRecipeBook.Domain.Entities;

namespace NutritionalRecipeBook.Application.ContractResolvers
{
    public class RecipeContractResolver : DefaultContractResolver
    {
        private readonly Dictionary<Type, string[]> _includedProperties;

        public RecipeContractResolver()
        {
            _includedProperties = InitializeIncludedProperties();
        }

        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            var allProperties = base.CreateProperties(type, memberSerialization);
            var filteredProperies = allProperties.Where(property => _includedProperties[type].Contains(property.UnderlyingName)).ToList();

            return filteredProperies;
        }

        private Dictionary<Type, string[]> InitializeIncludedProperties()
        {
            var includedProperies = new Dictionary<Type, string[]>();

            includedProperies[typeof(Recipe)] =
            [
                nameof(Recipe.RecipeName),
                nameof(Recipe.Description),
                nameof(Recipe.CookingSteps),
                nameof(Recipe.RecipeIngredients)
            ];

            includedProperies[typeof(CookingStep)] =
            [
                nameof(CookingStep.Instruction),
                nameof(CookingStep.StepOrder)
            ];

            includedProperies[typeof(RecipeIngredient)] =
            [
                nameof(RecipeIngredient.IngredientName),
                nameof(RecipeIngredient.Measurement),
                nameof(RecipeIngredient.Quantity)
            ];

            return includedProperies;
        }
    }
}
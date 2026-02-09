using NutritionalRecipeBook.Domain.Enums;

namespace NutritionalRecipeBook.Domain.Entities
{
    public class RecipeIngredient : BaseEntity
    {
        public int RecipeId { get; set; }

        public string IngredientName { get; set; }

        public float Quantity { get; set; }

        public Measurement Measurement { get; set; }

        public float? ServingWeightGrams { get; set; }

        public float? Calories { get; set; }

        public float? TotalFat { get; set; }

        public float? SaturatedFat { get; set; }

        public float? Cholesterol { get; set; }

        public float? Sodium { get; set; }

        public float? TotalCarbohydrate { get; set; }

        public float? DietaryFiber { get; set; }

        public float? Sugars { get; set; }

        public float? Protein { get; set; }

        public float? Potassium { get; set; }

        public float? Phosphorus { get; set; }
    }
}
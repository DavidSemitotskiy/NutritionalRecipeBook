using NutritionalRecipeBook.Domain.Enums;

namespace NutritionalRecipeBook.Application.DTOs
{
    public class RecipeIngredientDTO
    {
        public int? Id { get; set; }

        public int? RecipeId { get; set; }

        public string IngredientName { get; set; }

        public float Quantity { get; set; }

        public Measurement Measurement { get; set; }
    }
}
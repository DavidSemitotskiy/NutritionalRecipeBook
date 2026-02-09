using NutritionalRecipeBook.Domain.Enums;

namespace NutritionalRecipeBook.Api.Contracts
{
    public class UpdateRecipeIngredientContract
    {
        public int? Id { get; set; }

        public int? RecipeId { get; set; }

        public string IngredientName { get; set; }

        public float Quantity { get; set; }

        public Measurement Measurement { get; set; }
    }
}
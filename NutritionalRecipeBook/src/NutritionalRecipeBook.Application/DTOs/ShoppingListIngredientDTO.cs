using NutritionalRecipeBook.Domain.Enums;

namespace NutritionalRecipeBook.Application.DTOs
{
    public class ShoppingListIngredientDTO
    {
        public string IngredientName { get; set; }

        public float Quantity { get; set; }

        public Measurement Measurement { get; set; }
    }
}
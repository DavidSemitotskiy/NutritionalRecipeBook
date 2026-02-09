using NutritionalRecipeBook.Domain.Enums;

namespace NutritionalRecipeBook.Domain.Entities
{
    public class ShoppingListIngredient : BaseEntity
    {
        public int ShoppingListId { get; set; }

        public string IngredientName { get; set; }

        public float Quantity { get; set; }

        public Measurement Measurement { get; set; }
    }
}
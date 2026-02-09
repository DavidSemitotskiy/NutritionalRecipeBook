using NutritionalRecipeBook.Domain.Enums;

namespace NutritionalRecipeBook.Api.Contracts
{
    public class CreateRecipeIngredientContract
    {
        public string IngredientName { get; set; }

        public float Quantity { get; set; }

        public Measurement Measurement { get; set; }
    }
}
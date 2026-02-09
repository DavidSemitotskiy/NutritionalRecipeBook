namespace NutritionalRecipeBook.Domain.Entities
{
    public class ShoppingList : BaseEntity
    {
        public int UserId { get; set; }

        public ICollection<ShoppingListIngredient> ShoppingListIngredients { get; set; }
    }
}
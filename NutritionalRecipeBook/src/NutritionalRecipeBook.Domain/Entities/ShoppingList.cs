namespace NutritionalRecipeBook.Domain.Entities
{
    public class ShoppingList : UserRelatedEntity
    {
        public ICollection<ShoppingListIngredient> ShoppingListIngredients { get; set; }
    }
}
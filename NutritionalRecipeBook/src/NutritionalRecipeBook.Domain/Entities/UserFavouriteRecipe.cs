namespace NutritionalRecipeBook.Domain.Entities
{
    public class UserFavouriteRecipe
    {
        public string UserId { get; set; }

        public int RecipeId { get; set; }
    }
}
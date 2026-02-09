namespace NutritionalRecipeBook.Domain.Entities
{
    public class Rating : UserRelatedEntity
    {
        public int RecipeId { get; set; }

        public short Score { get; set; }
    }
}
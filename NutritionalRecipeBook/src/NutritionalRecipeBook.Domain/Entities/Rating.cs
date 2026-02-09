namespace NutritionalRecipeBook.Domain.Entities
{
    public class Rating : BaseEntity
    {
        public int UserId { get; set; }

        public int RecipeId { get; set; }

        public short Score { get; set; }
    }
}
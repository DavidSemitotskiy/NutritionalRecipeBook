namespace NutritionalRecipeBook.Domain.Entities
{
    public class Comment : BaseEntity
    {
        public int UserId { get; set; }

        public int RecipeId { get; set; }

        public string Content { get; set; }
    }
}
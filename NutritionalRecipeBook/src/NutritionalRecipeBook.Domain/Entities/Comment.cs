namespace NutritionalRecipeBook.Domain.Entities
{
    public class Comment : UserRelatedEntity
    {
        public int RecipeId { get; set; }

        public string Content { get; set; }
    }
}
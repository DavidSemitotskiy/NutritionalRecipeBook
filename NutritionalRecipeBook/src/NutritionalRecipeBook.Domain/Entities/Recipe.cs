namespace NutritionalRecipeBook.Domain.Entities
{
    public class Recipe : BaseEntity
    {
        public int UserId { get; set; }

        public string RecipeName { get; set; }

        public string Description { get; set; }

        public string Category { get; set; }

        public string Preparation { get; set; }

        public short? TotalCookingTime { get; set; }

        public short? ServingSize { get; set; }

        public string PhotoName { get; set; }

        public string PhotoFileName { get; set; }

        public string VideoTutorialName { get; set; }

        public string VideoTutorialFileName { get; set; }

        public ICollection<Comment> Comments { get; set; }

        public ICollection<CookingStep> CookingSteps { get; set; }

        public ICollection<Rating> Ratings { get; set; }

        public ICollection<RecipeIngredient> RecipeIngredients { get; set; }
    }
}
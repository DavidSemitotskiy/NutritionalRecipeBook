namespace NutritionalRecipeBook.Api.Contracts
{
    public class CreateRecipeContract
    {
        public string RecipeName { get; set; }

        public string Description { get; set; }

        public string Category { get; set; }

        public string Preparation { get; set; }

        public short? TotalCookingTime { get; set; }

        public short? ServingSize { get; set; }

        public IFormFile Photo { get; set; }

        public string VideoTutorialName { get; set; }

        public ICollection<CreateRecipeIngredientContract> RecipeIngredients { get; set; }

        public ICollection<CreateCookingStepContract> CookingSteps { get; set; }
    }
}
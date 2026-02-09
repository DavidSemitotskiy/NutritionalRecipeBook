namespace NutritionalRecipeBook.Application.DTOs
{
    public class CookingStepDTO
    {
        public int? Id { get; set; }

        public int? RecipeId { get; set; }

        public short StepOrder { get; set; }

        public string Instruction { get; set; }
    }
}
namespace NutritionalRecipeBook.Domain.Entities
{
    public class CookingStep : BaseEntity
    {
        public int RecipeId { get; set; }

        public short StepOrder { get; set; }

        public string Instruction { get; set; }
    }
}
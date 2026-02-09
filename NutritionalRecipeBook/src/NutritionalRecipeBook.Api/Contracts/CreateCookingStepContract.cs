namespace NutritionalRecipeBook.Api.Contracts
{
    public class CreateCookingStepContract
    {
        public short StepOrder { get; set; }

        public string Instruction { get; set; }
    }
}
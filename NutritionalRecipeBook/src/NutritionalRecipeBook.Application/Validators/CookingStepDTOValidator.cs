using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Validators
{
    public class CookingStepDTOValidator : AbstractValidator<CookingStepDTO>
    {
        private const short StepOrderMinValue = 0;
        private const short IdMinValue = 0;
        private const short RecipeIdMinValue = 0;

        public CookingStepDTOValidator()
        {
            RuleFor(cookingStepDTO => cookingStepDTO.Id)
                .GreaterThan(IdMinValue)
                .When(cookingStepDTO => cookingStepDTO.Id != null);

            RuleFor(cookingStepDTO => cookingStepDTO.RecipeId)
                .GreaterThan(RecipeIdMinValue)
                .When(cookingStepDTO => cookingStepDTO.RecipeId != null);

            RuleFor(cookingStepDTO => cookingStepDTO.StepOrder).GreaterThan(StepOrderMinValue);

            RuleFor(cookingStepDTO => cookingStepDTO.Instruction)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(ColumnConfigurationConstants.InstructionMaxLength);
        }
    }
}
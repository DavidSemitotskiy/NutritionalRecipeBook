using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;

namespace NutritionalRecipeBook.Application.Validators
{
    public class RecipeDTOsValidator : AbstractValidator<IEnumerable<RecipeDTO>>
    {
        private const string RecipesPropertyName = "Recipes";

        public RecipeDTOsValidator()
        {
            RuleFor(recipeDTOs => recipeDTOs)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .ForEach(ruleBuilder => ruleBuilder.SetValidator(new RecipeDTOValidator()))
                .OverridePropertyName(RecipesPropertyName);
        }
    }
}
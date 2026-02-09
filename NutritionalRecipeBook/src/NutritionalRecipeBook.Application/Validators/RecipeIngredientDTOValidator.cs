using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Validators
{
    public class RecipeIngredientDTOValidator : AbstractValidator<RecipeIngredientDTO>
    {
        private const short QuantityMinValue = 0;
        private const short IdMinValue = 0;
        private const short RecipeIdMinValue = 0;

        public RecipeIngredientDTOValidator()
        {
            RuleFor(recipeIngredientDTO => recipeIngredientDTO.Id)
                .GreaterThan(IdMinValue)
                .When(recipeIngredientDTO => recipeIngredientDTO.Id != null);

            RuleFor(recipeIngredientDTO => recipeIngredientDTO.RecipeId)
                .GreaterThan(RecipeIdMinValue)
                .When(recipeIngredientDTO => recipeIngredientDTO.RecipeId != null);

            RuleFor(recipeIngredientDTO => recipeIngredientDTO.IngredientName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(ColumnConfigurationConstants.IngredientNameMaxLength);

            RuleFor(recipeIngredientDTO => recipeIngredientDTO.Quantity).GreaterThan(QuantityMinValue);
            RuleFor(recipeIngredientDTO => recipeIngredientDTO.Measurement).IsInEnum();
        }
    }
}
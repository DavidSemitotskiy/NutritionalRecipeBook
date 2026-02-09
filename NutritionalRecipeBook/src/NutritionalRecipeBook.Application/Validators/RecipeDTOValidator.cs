using FluentValidation;
using NutritionalRecipeBook.Application.Constants;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Domain.Constants;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Validators
{
    public class RecipeDTOValidator : AbstractValidator<RecipeDTO>
    {
        private const short TotalCookingTimeMinValue = 0;
        private const short ServingSizeMinValue = 0;

        public RecipeDTOValidator()
        {
            RuleFor(recipeDTO => recipeDTO.RecipeName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(ColumnConfigurationConstants.RecipeNameMaxLength);

            RuleFor(recipeDTO => recipeDTO.Description)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(ColumnConfigurationConstants.DescriptionMaxLength)
                .When(recipeDTO => recipeDTO.Description != null);

            RuleFor(recipeDTO => recipeDTO.Category)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(ColumnConfigurationConstants.CategoryMaxLength)
                .When(recipeDTO => recipeDTO.Category != null);

            RuleFor(recipeDTO => recipeDTO.Preparation)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(ColumnConfigurationConstants.PreparationMaxLength)
                .When(recipeDTO => recipeDTO.Preparation != null);

            RuleFor(recipeDTO => recipeDTO.Photo)
                .SetValidator(new MultimediaFileValidator(ContentTypeNames.Image, FileExtensions.Jpg))
                .When(recipeDTO => recipeDTO.Photo != null);

            RuleFor(recipeDTO => recipeDTO.VideoTutorialName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(ColumnConfigurationConstants.VideoTutorialNameMaxLength)
                .When(recipeDTO => recipeDTO.VideoTutorialName != null);

            RuleFor(recipeDTO => recipeDTO.TotalCookingTime)
                .GreaterThan(TotalCookingTimeMinValue)
                .When(recipeDTO => recipeDTO.TotalCookingTime != null);

            RuleFor(recipeDTO => recipeDTO.ServingSize)
                .GreaterThan(ServingSizeMinValue)
                .When(recipeDTO => recipeDTO.ServingSize != null);

            RuleFor(recipeDTO => recipeDTO.RecipeIngredients)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .ForEach(ruleBuilder => ruleBuilder.SetValidator(new RecipeIngredientDTOValidator()))
                .When(recipeDTO => recipeDTO.RecipeIngredients != null);

            RuleFor(recipeDTO => recipeDTO.CookingSteps)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .ForEach(ruleBuilder => ruleBuilder.SetValidator(new CookingStepDTOValidator()))
                .When(recipeDTO => recipeDTO.CookingSteps != null);
        }
    }
}
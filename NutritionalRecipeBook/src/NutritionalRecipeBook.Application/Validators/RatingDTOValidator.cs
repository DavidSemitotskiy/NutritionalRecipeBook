using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Validators
{
    public class RatingDTOValidator : AbstractValidator<RatingDTO>
    {
        private const short ScoreMinValue = 0;

        public RatingDTOValidator()
        {
            RuleFor(ratingDTO => ratingDTO.Score)
                .InclusiveBetween(ScoreMinValue, ColumnConfigurationConstants.ScoreMaxLength);
        }
    }
}
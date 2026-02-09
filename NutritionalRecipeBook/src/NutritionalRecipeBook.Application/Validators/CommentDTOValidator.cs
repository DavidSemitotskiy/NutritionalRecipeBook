using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Validators
{
    public class CommentDTOValidator : AbstractValidator<CommentDTO>
    {
        public CommentDTOValidator()
        {
            RuleFor(commentDTO => commentDTO.Content)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(ColumnConfigurationConstants.ContentMaxLength);
        }
    }
}
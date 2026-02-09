using FluentValidation;
using NutritionalRecipeBook.Application.Attributes;
using NutritionalRecipeBook.Domain.Models;

namespace NutritionalRecipeBook.Application.Validators
{
    [ExcludeValidator]
    public class MultimediaFileValidator : AbstractValidator<MultimediaFile>
    {
        private const short PhotoNameMaxLength = 256;

        public MultimediaFileValidator(string contentType, string extension)
        {
            RuleFor(multimediaFile => multimediaFile.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(PhotoNameMaxLength);

            RuleFor(multimediaFile => multimediaFile.Content).NotNull();
            RuleFor(multimediaFile => multimediaFile.ContentType).Equal(contentType);
            RuleFor(multimediaFile => multimediaFile.Extension).Equal(extension);
        }
    }
}
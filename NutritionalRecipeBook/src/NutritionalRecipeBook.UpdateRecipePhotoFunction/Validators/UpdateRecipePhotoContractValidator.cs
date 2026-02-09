using FluentValidation;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Constants;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Contracts;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Validators
{
    public class UpdateRecipePhotoContractValidator : AbstractValidator<UpdateRecipePhotoContract>
    {
        private const string InvalidPhotoFileExtensionMessage = "{PropertyName} must end with '.jpg'.";
        private const short FileNameMaxLength = 256;

        public UpdateRecipePhotoContractValidator()
        {
            RuleFor(updateRecipePhotoContract => updateRecipePhotoContract.PreviousPhotoName)
                .NotEmpty()
                .When(updateRecipePhotoContract => updateRecipePhotoContract.PreviousPhotoName != null);

            RuleFor(updateRecipePhotoContract => updateRecipePhotoContract.Photo)
                .ChildRules(childRules =>
                {
                    childRules
                        .RuleFor(photo => photo.FileName)
                        .Cascade(CascadeMode.Stop)
                        .Must(fileName => fileName.ToLower().EndsWith(FileExtensions.Jpg))
                        .WithMessage(InvalidPhotoFileExtensionMessage)
                        .MaximumLength(FileNameMaxLength);
                })
                .When(updateRecipePhotoContract => updateRecipePhotoContract.Photo != null);
        }
    }
}
using FluentValidation;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Infrastructure.Constants;

namespace NutritionalRecipeBook.Application.Validators
{
    public class RegistrationDTOValidator : AbstractValidator<RegistrationDTO>
    {
        public const short PasswordMaxLength = 64;
        private const string AlphabeticOnlyRegex = "^[a-zA-Z]+$";
        private const string AlphabeticOnlyMessage = "'{0}' should contain only alphabetic characters.";

        public RegistrationDTOValidator()
        {
            RuleFor(registrationDTO => registrationDTO.Email)
                .MaximumLength(ColumnConfigurationConstants.EmailMaxLength);

            RuleFor(registrationDTO => registrationDTO.UserName)
                .MaximumLength(ColumnConfigurationConstants.UserNameMaxLength);

            RuleFor(registrationDTO => registrationDTO.Password)
                .MaximumLength(PasswordMaxLength);

            RuleFor(registrationDTO => registrationDTO.FirstName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Matches(AlphabeticOnlyRegex)
                .WithMessage(string.Format(AlphabeticOnlyMessage, "{PropertyName}"))
                .MaximumLength(ColumnConfigurationConstants.FirstNameMaxLength);

            RuleFor(registrationDTO => registrationDTO.LastName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Matches(AlphabeticOnlyRegex)
                .WithMessage(string.Format(AlphabeticOnlyMessage, "{PropertyName}"))
                .MaximumLength(ColumnConfigurationConstants.LastNameMaxLength);
        }
    }
}
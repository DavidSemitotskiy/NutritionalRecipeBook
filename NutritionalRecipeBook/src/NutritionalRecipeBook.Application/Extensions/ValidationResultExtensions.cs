using Microsoft.AspNetCore.Identity;
using FluentValidation.Results;

namespace NutritionalRecipeBook.Application.Extensions
{
    public static class ValidationResultExtensions
    {
        public static IdentityResult ToFailedIdentityResult(this ValidationResult validationResult)
        {
            var identityErrors = validationResult.Errors.Select(validationFailure => new IdentityError
            {
                Code = validationFailure.ErrorCode,
                Description = validationFailure.ErrorMessage
            }).ToArray();

            return IdentityResult.Failed(identityErrors);
        }
    }
}
using FluentValidation;
using NutritionalRecipeBook.Application.Exceptions;

namespace NutritionalRecipeBook.Api.Middleware
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException validationException)
            {
                await HandleValidationExceptionAsync(context, validationException);
            }
            catch (ForbiddenException forbiddenException)
            {
                await HandleForbiddenException(context, forbiddenException);
            }
        }

        private async Task HandleValidationExceptionAsync(HttpContext context, ValidationException validationException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            if (validationException.Errors.Count() == 0)
            {
                await context.Response.WriteAsJsonAsync(validationException.Message);

                return;
            }

            var errors = validationException.Errors.Select(validationFailure => new
            {
                validationFailure.PropertyName,
                validationFailure.ErrorMessage
            });

            var response = new
            {
                Errors = errors
            };

            await context.Response.WriteAsJsonAsync(response);
        }

        private async Task HandleForbiddenException(HttpContext context, ForbiddenException forbiddenException)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;

            await context.Response.WriteAsJsonAsync(forbiddenException.Message);
        }
    }
}
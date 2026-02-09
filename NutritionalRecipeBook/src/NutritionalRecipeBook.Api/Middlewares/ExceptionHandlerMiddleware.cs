using FluentValidation;
using NutritionalRecipeBook.Application.Exceptions;

namespace NutritionalRecipeBook.Api.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private const string DefaultMessage = "Something went wrong, try again.";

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
                await HandleForbiddenExceptionAsync(context, forbiddenException);
            }
            catch (Exception)
            {
                await HandleExceptionAsync(context);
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

        private async Task HandleForbiddenExceptionAsync(HttpContext context, ForbiddenException forbiddenException)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;

            await context.Response.WriteAsJsonAsync(forbiddenException.Message);
        }

        private async Task HandleExceptionAsync(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(DefaultMessage);
        }
    }
}
using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Middleware;
using FluentValidation;
using NutritionalRecipeBook.UpdateRecipePhotoFunction.Exceptions;

namespace NutritionalRecipeBook.UpdateRecipePhotoFunction.Middlewares
{
    public class ExceptionHandlerMiddleware : IFunctionsWorkerMiddleware
    {
        private const string DefaultMessage = "Something went wrong, try again.";

        public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (ValidationException exception)
            {
                await HandleValidationExceptionAsync(context, exception);
            }
            catch (UpdateRecipePhotoException exception)
            {
                await HandleUpdateRecipePhotoExceptionAsync(context, exception);
            }
            catch (Exception)
            {
                await HandleExceptionAsync(context);
            }
        }

        private async Task HandleValidationExceptionAsync(FunctionContext context, ValidationException exception)
        {
            var response = await CreateHttpResponseDataAsync(context);
            response.StatusCode = HttpStatusCode.BadRequest;
            await response.WriteAsJsonAsync(new { exception.Errors });

            context.GetInvocationResult().Value = response;
        }

        private async Task HandleUpdateRecipePhotoExceptionAsync(FunctionContext context, UpdateRecipePhotoException exception)
        {
            var response = await CreateHttpResponseDataAsync(context);
            response.StatusCode = HttpStatusCode.InternalServerError;
            await response.WriteAsJsonAsync(exception.Message);

            context.GetInvocationResult().Value = response;
        }

        private async Task HandleExceptionAsync(FunctionContext context)
        {
            var response = await CreateHttpResponseDataAsync(context);
            response.StatusCode = HttpStatusCode.InternalServerError;
            await response.WriteAsJsonAsync(DefaultMessage);

            context.GetInvocationResult().Value = response;
        }

        private async Task<HttpResponseData> CreateHttpResponseDataAsync(FunctionContext context)
        {
            var request = await context.GetHttpRequestDataAsync();

            return request.CreateResponse();
        }
    }
}
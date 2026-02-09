using NutritionalRecipeBook.Api.Middlewares;

namespace NutritionalRecipeBook.Api.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder applicationBuilder)
        {
            applicationBuilder.UseMiddleware<ExceptionHandlerMiddleware>();

            return applicationBuilder;
        }
    }
}
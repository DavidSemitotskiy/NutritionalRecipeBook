using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Application.Services;
using NutritionalRecipeBook.Application.Wrappers;

namespace NutritionalRecipeBook.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration config)
        {
            // Register stateless services.
            services.AddTransient<IEncoding, EncodingWrapper>();
            services.AddTransient<IRecipeConverter, RecipeConverterWrapper>();
            services.AddTransient<INutrientsService, NutrientsService>();
            services.AddTransient<IMultimediaService, MultimediaService>();

            services.AddScoped<IExportRecipesService, ExportRecipesService>();
            services.AddScoped<IImportRecipesService, ImportRecipesService>();
            services.AddScoped<IRecipeService, RecipeService>();
            services.AddScoped<IShoppingListService, ShoppingListService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IRatingService, RatingService>();

            return services;
        }
    }
}